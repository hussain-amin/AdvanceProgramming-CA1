import socket
import json
import mysql.connector
from mysql.connector import errorcode
import datetime
import logging
import os
import ssl
from dotenv import load_dotenv

# Load environment variables from .env file
load_dotenv()

# Setup logging for audit trail
logging.basicConfig(
    filename='server_audit.log',
    level=logging.INFO,
    format='%(asctime)s - %(message)s'
)

def initialize_database():
    # Create database and table if they don't exist
    try:
        db_host = os.getenv('DB_HOST', 'localhost')
        db_user = os.getenv('DB_USER', 'root')
        db_password = os.getenv('DB_PASSWORD', '')
        
        conn = mysql.connector.connect(
            host=db_host,
            user=db_user,
            password=db_password
        )
        cursor = conn.cursor()
        
        # Create database
        cursor.execute("CREATE DATABASE IF NOT EXISTS dbs_applications;")
        cursor.execute("USE dbs_applications;")
        
        # Create table
        create_table_query = """
        CREATE TABLE IF NOT EXISTS applicants (
            id INT AUTO_INCREMENT PRIMARY KEY,
            name VARCHAR(100),
            address TEXT,
            qualifications TEXT,
            course VARCHAR(100),
            course_code INT,
            start_year INT,
            start_month INT,
            registration_number VARCHAR(50),
            created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
        );
        """
        cursor.execute(create_table_query)
        
        print("[DB] Database and table ready.")
        logging.info("Database initialized successfully")
        cursor.close()
        conn.close()
        
    except mysql.connector.Error as err:
        if err.errno == errorcode.ER_ACCESS_DENIED_ERROR:
            print("[DB ERROR] Database credentials are incorrect")
            logging.error("Database credentials incorrect")
        else:
            print(f"[DB ERROR] {err}")
            logging.error(f"Database error: {err}")

def save_application(applicant):
    # Save applicant to database and return registration number
    try:
        db_host = os.getenv('DB_HOST', 'localhost')
        db_user = os.getenv('DB_USER', 'root')
        db_password = os.getenv('DB_PASSWORD', '')
        
        conn = mysql.connector.connect(
            host=db_host,
            user=db_user,
            password=db_password,
            database="dbs_applications"
        )
        cursor = conn.cursor()
        
        # Map course to code
        course_mapping = {
            "MSc Cyber Security": 1,
            "MSc Information Systems & Computing": 2,
            "MSc Data Analytics": 3
        }
        course_code = course_mapping.get(applicant.get("Course"), 1)
        
        # Validate data on server side too
        if not all(k in applicant for k in ["Name", "Address", "Qualifications", "Course", "StartYear", "StartMonth"]):
            logging.warning("Missing required fields in application")
            return None
        
        # Validate year and month ranges
        try:
            year = int(applicant["StartYear"])
            month = int(applicant["StartMonth"])
            if not (2025 <= year <= 2030) or not (1 <= month <= 12):
                logging.warning(f"Invalid year or month: {year}-{month}")
                return None
        except (ValueError, TypeError):
            logging.warning("Invalid year/month format")
            return None
        
        # Insert into database
        insert_query = """
        INSERT INTO applicants 
        (name, address, qualifications, course, course_code, start_year, start_month)
        VALUES (%s, %s, %s, %s, %s, %s, %s);
        """
        
        values = (
            applicant["Name"],
            applicant["Address"],
            applicant["Qualifications"],
            applicant["Course"],
            course_code,
            applicant["StartYear"],
            applicant["StartMonth"]
        )
        
        cursor.execute(insert_query, values)
        conn.commit()
        
        # Get ID and generate registration number
        db_id = cursor.lastrowid
        year = applicant["StartYear"]
        four_digit_id = str(db_id).zfill(4)
        reg_number = f"{year}{course_code}{four_digit_id}"
        
        # Update registration number
        update_query = "UPDATE applicants SET registration_number = %s WHERE id = %s;"
        cursor.execute(update_query, (reg_number, db_id))
        conn.commit()
        
        logging.info(f"Application saved: {applicant['Name']} - {reg_number}")
        
        cursor.close()
        conn.close()
        
        return reg_number
    
    except mysql.connector.Error as err:
        if err.errno == errorcode.ER_ACCESS_DENIED_ERROR:
            print("[DB ERROR] Database credentials incorrect")
            logging.error("Database credentials incorrect")
        else:
            print(f"[DB ERROR] {err}")
            logging.error(f"Database error: {err}")
        return None
    except Exception as e:
        print(f"[ERROR] {str(e)}")
        logging.error(f"Unexpected error: {str(e)}")
        return None

def start_server(host="127.0.0.1", port=5000):
    """Start TCP server with TLS and listen for connections"""
    
    initialize_database()
    
    print(f"[SERVER] Starting secure server on {host}:{port}...")
    logging.info(f"Server starting on {host}:{port}")
    
    # Create SSL context
    context = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
    context.load_cert_chain("server.crt", "server.key")
    
    server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    server_socket.bind((host, port))
    server_socket.listen(5)
    
    print("[SERVER] Waiting for clients...")
    logging.info("Server listening for connections")
    
    try:
        while True:
            try:
                client_socket, addr = server_socket.accept()
                # Wrap socket with SSL
                client_socket = context.wrap_socket(client_socket, server_side=True)
                print(f"[SERVER] Secure connection from {addr}")
                logging.info(f"Client connected from {addr}")
                
                try:
                    client_socket.settimeout(10)
                    data = client_socket.recv(4096).decode("utf-8")
                    
                    if not data:
                        print("[SERVER] No data received")
                        logging.warning("Empty data received")
                        client_socket.send(b"ERROR: No data received.")
                        continue
                    
                    try:
                        applicant = json.loads(data)
                        print(f"[SERVER] Received application: {applicant.get('Name', 'Unknown')}")
                        logging.info(f"Application received: {applicant.get('Name', 'Unknown')}")
                        
                        # Save application
                        reg_number = save_application(applicant)
                        if reg_number:
                            print(f"[SERVER] Generated Registration Number: {reg_number}")
                            client_socket.send(reg_number.encode("utf-8"))
                        else:
                            print("[SERVER] Failed to save application")
                            client_socket.send(b"ERROR: Failed to save application.")
                    
                    except json.JSONDecodeError:
                        print("[SERVER] Invalid JSON received")
                        logging.error("Invalid JSON received")
                        client_socket.send(b"ERROR: Invalid data.")
                
                except socket.timeout:
                    print("[SERVER] Client timeout")
                    logging.warning("Client timeout")
                    client_socket.send(b"ERROR: Request timeout.")
                except Exception as e:
                    print(f"[SERVER] Error: {str(e)}")
                    logging.error(f"Client error: {str(e)}")
                
                finally:
                    client_socket.close()
                    logging.info(f"Connection closed with {addr}")
            
            except Exception as e:
                print(f"[SERVER] Error accepting connection: {str(e)}")
                logging.error(f"Accept error: {str(e)}")
                continue
    
    except KeyboardInterrupt:
        print("\n[SERVER] Shutting down...")
        logging.info("Server shutdown")
    except Exception as e:
        print(f"[SERVER] Server error: {str(e)}")
        logging.error(f"Server error: {str(e)}")
    finally:
        server_socket.close()
        print("[SERVER] Server closed.")
        logging.info("Server closed")

if __name__ == "__main__":
    start_server()
