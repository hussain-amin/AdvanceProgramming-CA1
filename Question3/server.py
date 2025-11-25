import socket
import json
import mysql.connector
from mysql.connector import errorcode
import datetime


# -----------------------------
#  DATABASE INITIALIZATION
# -----------------------------
def initialize_database():
    """Create database and table if they don't already exist."""

    try:
        # Connect without specifying DB (for initial creation)
        conn = mysql.connector.connect(
            host="localhost",
            user="root",
            password=""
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
        cursor.close()
        conn.close()

    except mysql.connector.Error as err:
        print(f"[DB ERROR] {err}")


# -----------------------------
#  SAVE APPLICATION TO DATABASE
# -----------------------------
def save_application(applicant):
    """Insert applicant data into MySQL DB and return new registration number."""

    try:
        conn = mysql.connector.connect(
            host="localhost",
            user="root",
            password="",
            database="dbs_applications"
        )
        cursor = conn.cursor()

        # Map course name to course code (1, 2, or 3)
        course_mapping = {
            "MSc Cyber Security": 1,
            "MSc Information Systems & Computing": 2,
            "MSc Data Analytics": 3
        }
        course_code = course_mapping.get(applicant["Course"], 1)

        # insert data into table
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

        # Get the auto-generated ID
        db_id = cursor.lastrowid

        # Generate registration number: year-course_code-4digit_id
        year = applicant["StartYear"]
        four_digit_id = str(db_id).zfill(4)  # Pad with zeros to make 4 digits
        reg_number = f"{year}-{course_code}-{four_digit_id}"

        # Update the registration_number in the database
        update_query = "UPDATE applicants SET registration_number = %s WHERE id = %s;"
        cursor.execute(update_query, (reg_number, db_id))
        conn.commit()

        cursor.close()
        conn.close()

        return reg_number

    except mysql.connector.Error as err:
        print(f"[DB ERROR] {err}")
        return None
    except Exception as err:
        print(f"[ERROR] Unexpected error: {err}")
        return None


# -----------------------------
#  TCP SERVER LOGIC
# -----------------------------
def start_server(host="127.0.0.1", port=5000):
    """Start TCP server and wait for client connections."""

    initialize_database()

    print(f"[SERVER] Starting server on {host}:{port}...")
    server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    server_socket.bind((host, port))
    server_socket.listen(5)

    print("[SERVER] Waiting for clients...")
    print("[SERVER] Press Ctrl+C to shutdown...")

    try:
        while True:
            client_socket, addr = server_socket.accept()
            print(f"[SERVER] Connected to {addr}")

            data = client_socket.recv(4096).decode("utf-8")

            try:
                applicant = json.loads(data)
                print(f"[SERVER] Received application: {applicant}")

                # Save application
                reg_number = save_application(applicant)
                if reg_number:
                    print("[SERVER] Generated Registration Number:", reg_number)
                    # Send back to client
                    client_socket.send(reg_number.encode("utf-8"))
                else:
                    print("[SERVER] Failed to save application.")
                    client_socket.send(b"ERROR: Failed to save application.")

            except json.JSONDecodeError:
                print("[SERVER] Invalid JSON received.")
                client_socket.send(b"ERROR: Invalid data.")

            client_socket.close()

    except KeyboardInterrupt:
        print("\n[SERVER] Shutting down...")
        server_socket.close()
        print("[SERVER] Server closed successfully.")


# -----------------------------
#  RUN SERVER
# -----------------------------
if __name__ == "__main__":
    start_server()
