import socket
import json
import logging
import ssl

# Setup logging for audit trail
logging.basicConfig(
    filename='client_audit.log',
    level=logging.INFO,
    format='%(asctime)s - %(message)s'
)

def validate_name(name):
    #Check if name is valid (2-100 chars, no special chars)
    name = name.strip()
    if len(name) < 2 or len(name) > 100:
        return False
    # Only allow letters, spaces, hyphens, apostrophes
    for char in name:
        if not (char.isalpha() or char in " '-"):
            return False
    return True

def validate_address(address):
    #Check if address is valid (5-300 chars)
    address = address.strip()
    return 5 <= len(address) <= 300

def validate_year(year_str):
    #Check if year is valid (2025-2030)
    try:
        year = int(year_str.strip())
        return 2025 <= year <= 2030
    except ValueError:
        return False

def validate_month(month_str):
    #Check if month is valid (1-12)
    try:
        month = int(month_str.strip())
        return 1 <= month <= 12
    except ValueError:
        return False

def validate_qualifications(quals):
    #Check if qualifications is not empty and reasonable length
    quals = quals.strip()
    return 2 <= len(quals) <= 500

def get_valid_input(prompt, validator):
    #Keep asking until user gives valid input
    while True:
        user_input = input(prompt)
        if validator(user_input):
            return user_input.strip()
        print("Invalid input. Please try again.")

def run_client(server_host="127.0.0.1", server_port=5000):
    print("=== DBS Application Form ===")
    applicant = {}
    
    # Get name with validation
    applicant["Name"] = get_valid_input("Enter Name: ", validate_name)
    logging.info(f"Name: {applicant['Name']}")
    
    # Get address with validation
    applicant["Address"] = get_valid_input("Enter Address: ", validate_address)
    logging.info(f"Address: {applicant['Address']}")
    
    # Get qualifications with validation
    applicant["Qualifications"] = get_valid_input("Enter Educational Qualifications: ", validate_qualifications)
    logging.info(f"Qualifications: {applicant['Qualifications']}")
    
    # Course selection
    print("\nSelect Course:")
    print("1. MSc Cyber Security")
    print("2. MSc Information Systems & Computing")
    print("3. MSc Data Analytics")
    
    courses = {
        "1": "MSc Cyber Security",
        "2": "MSc Information Systems & Computing",
        "3": "MSc Data Analytics"
    }
    
    course_choice = get_valid_input(
        "Enter Course Number (1-3): ",
        lambda x: x.strip() in courses
    )
    applicant["Course"] = courses[course_choice]
    logging.info(f"Course: {applicant['Course']}")
    
    # Get year with validation
    year_input = get_valid_input(
        "Enter Intended Start Year (2025-2030): ",
        validate_year
    )
    applicant["StartYear"] = int(year_input)
    logging.info(f"Start Year: {applicant['StartYear']}")
    
    # Get month with validation
    month_input = get_valid_input(
        "Enter Intended Start Month (1-12): ",
        validate_month
    )
    applicant["StartMonth"] = int(month_input)
    logging.info(f"Start Month: {applicant['StartMonth']}")
    
    # Connect to server with TLS
    try:
        context = ssl.create_default_context()
        context.check_hostname = False
        context.verify_mode = ssl.CERT_NONE
        
        client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        client_socket.settimeout(10)
        client_socket = context.wrap_socket(client_socket, server_hostname=server_host)
        client_socket.connect((server_host, server_port))
        logging.info(f"Connected to server at {server_host}:{server_port} (TLS)")
        
    except socket.timeout:
        print("Error: Connection to server timed out.")
        logging.error("Connection timeout")
        return
    except ConnectionRefusedError:
        print(f"Error: Could not connect to server at {server_host}:{server_port}")
        logging.error("Connection refused")
        return
    except Exception as e:
        print(f"Error: {str(e)}")
        logging.error(f"Connection error: {str(e)}")
        return
    
    # Send data to server
    try:
        data_to_send = json.dumps(applicant)
        client_socket.send(data_to_send.encode("utf-8"))
        logging.info(f"Data sent for {applicant['Name']}")
        
    except Exception as e:
        print(f"Error sending data: {str(e)}")
        logging.error(f"Send error: {str(e)}")
        client_socket.close()
        return
    
    # Receive registration number
    try:
        client_socket.settimeout(10)
        reg_number = client_socket.recv(1024).decode("utf-8")
        
        if reg_number.startswith("ERROR"):
            print(f"Server error: {reg_number}")
            logging.error(f"Server error: {reg_number}")
        else:
            print(f"\nRegistration Number: {reg_number}")
            logging.info(f"Registration successful: {reg_number}")
    
    except socket.timeout:
        print("Error: No response from server")
        logging.error("Receive timeout")
    except Exception as e:
        print(f"Error receiving data: {str(e)}")
        logging.error(f"Receive error: {str(e)}")
    
    finally:
        client_socket.close()
        logging.info("Connection closed")

if __name__ == "__main__":
    try:
        run_client()
    except KeyboardInterrupt:
        print("\nApplication cancelled.")
        logging.info("User cancelled application")
    except Exception as e:
        print(f"Unexpected error: {str(e)}")
        logging.error(f"Unexpected error: {str(e)}")
