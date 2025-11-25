import socket
import json

def run_client(server_host="127.0.0.1", server_port=5000):
    # Collect applicant info from CLI
    print("=== DBS Application Form ===")
    applicant = {}
    applicant["Name"] = input("Enter Name: ")
    applicant["Address"] = input("Enter Address: ")
    applicant["Qualifications"] = input("Enter Educational Qualifications: ")
    
    # Course selection with serial numbers
    print("\nSelect Course:")
    print("1. MSc Cyber Security")
    print("2. MSc Information Systems & Computing")
    print("3. MSc Data Analytics")
    course_choice = input("Enter Course Number (1-3): ").strip()
    
    courses = {
        "1": "MSc Cyber Security",
        "2": "MSc Information Systems & Computing",
        "3": "MSc Data Analytics"
    }
    
    if course_choice in courses:
        applicant["Course"] = courses[course_choice]
    else:
        print("Invalid course selection. Using default: MSc Cyber Security")
        applicant["Course"] = "MSc Cyber Security"
    
    applicant["StartYear"] = int(input("Enter Intended Start Year (YYYY): "))
    applicant["StartMonth"] = int(input("Enter Intended Start Month (1-12): "))

    # Connect to server
    client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    client_socket.connect((server_host, server_port))

    # Send JSON data
    data_to_send = json.dumps(applicant)
    client_socket.send(data_to_send.encode("utf-8"))

    # Receive registration number
    reg_number = client_socket.recv(1024).decode("utf-8")
    print(f"\n✅ Registration Number: {reg_number}")

    # Close connection
    client_socket.close()


if __name__ == "__main__":
    run_client()
