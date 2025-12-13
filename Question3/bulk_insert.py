import mysql.connector
from mysql.connector import errorcode
import os
from dotenv import load_dotenv
from datetime import datetime

load_dotenv()

# Get credentials
db_host = os.getenv('DB_HOST', 'localhost')
db_user = os.getenv('DB_USER', 'root')
db_password = os.getenv('DB_PASSWORD', '')

# Test data - 25 applicants
test_data = [
    ("Alice Johnson", "42 Maple Street, Dublin 4", "BA Computer Science, Trinity College", "MSc Cyber Security", 1, 2025, 9),
    ("Bob Smith", "15 Oak Avenue, Cork", "BSc Information Technology, Cork Institute", "MSc Information Systems & Computing", 2, 2026, 1),
    ("Claire O'Brien", "78 Elm Road, Galway", "BEng Software Engineering, NUI Galway", "MSc Data Analytics", 3, 2025, 10),
    ("David Murphy", "23 Pine Lane, Dublin 6", "BSc Cyber Security, DCU", "MSc Cyber Security", 1, 2026, 2),
    ("Emma Wilson", "56 Ash Grove, Limerick", "BA Business Information Systems, UL", "MSc Information Systems & Computing", 2, 2025, 11),
    ("Frank Collins", "89 Birch Street, Dublin 2", "MSc Computer Science, Trinity", "MSc Data Analytics", 3, 2026, 3),
    ("Grace McCarthy", "34 Cedar Road, Waterford", "BSc Statistics, WIT", "MSc Data Analytics", 3, 2025, 9),
    ("Henry O'Neill", "67 Willow Lane, Dublin 8", "BEng Information Technology, DIT", "MSc Cyber Security", 1, 2026, 4),
    ("Iris Kelly", "12 Spruce Avenue, Donegal", "BA Information Management, IT Sligo", "MSc Information Systems & Computing", 2, 2025, 12),
    ("Jack Ryan", "45 Poplar Street, Dublin 1", "BSc Computer Science, UCD", "MSc Cyber Security", 1, 2026, 5),
    ("Karen Lee", "90 Alder Road, Athlone", "BEng Software Development, Athlone IT", "MSc Data Analytics", 3, 2026, 1),
    ("Liam Doherty", "28 Hazel Lane, Dublin 11", "BSc Information Systems, AIT", "MSc Information Systems & Computing", 2, 2026, 2),
    ("Mia Thompson", "73 Juniper Street, Cork", "BA Computer Science, CIT", "MSc Cyber Security", 1, 2025, 8),
    ("Noah Garcia", "50 Sycamore Road, Dublin 3", "MSc IT Management, Trinity College", "MSc Data Analytics", 3, 2026, 6),
    ("Olivia Brown", "81 Chestnut Avenue, Galway", "BSc Web Development, Galway-Mayo IT", "MSc Information Systems & Computing", 2, 2025, 7),
    ("Patrick Walsh", "37 Laurel Lane, Limerick", "BEng Cybersecurity, UL", "MSc Cyber Security", 1, 2026, 8),
    ("Quinn Martin", "64 Magnolia Street, Dublin 7", "BSc Computer Networks, DIT", "MSc Data Analytics", 3, 2025, 9),
    ("Rachel Davis", "19 Rowan Road, Waterford", "BA Business Analytics, WIT", "MSc Information Systems & Computing", 2, 2026, 3),
    ("Samuel White", "41 Cypress Lane, Dublin 9", "BSc Information Technology, NCI", "MSc Cyber Security", 1, 2025, 10),
    ("Tina Robinson", "76 Dogwood Avenue, Donegal", "BEng Software Engineering, IT Sligo", "MSc Data Analytics", 3, 2026, 7),
    ("Uma Patel", "22 Fir Street, Dublin 12", "MSc Computer Science, UCD", "MSc Information Systems & Computing", 2, 2025, 8),
    ("Victor Andres", "55 Ginkgo Road, Cork", "BSc Cybersecurity, Cork Institute", "MSc Cyber Security", 1, 2026, 9),
    ("Wendy Hughes", "88 Tulip Lane, Galway", "BA Information Technology, NUI Galway", "MSc Data Analytics", 3, 2025, 11),
    ("Xavier Ford", "33 Zinnia Avenue, Dublin 5", "BEng Network Engineering, DCU", "MSc Information Systems & Computing", 2, 2026, 4),
    ("Yara Hassan", "61 Hollyhock Street, Limerick", "BSc Data Science, UL", "MSc Data Analytics", 3, 2026, 5),
]

try:
    conn = mysql.connector.connect(
        host=db_host,
        user=db_user,
        password=db_password,
        database="dbs_applications"
    )
    cursor = conn.cursor()
    
    insert_query = """
    INSERT INTO applicants 
    (name, address, qualifications, course, course_code, start_year, start_month)
    VALUES (%s, %s, %s, %s, %s, %s, %s);
    """
    
    for data in test_data:
        cursor.execute(insert_query, data)
        db_id = cursor.lastrowid
        
        # Generate registration number
        year = data[5]
        course_code = data[4]
        four_digit_id = str(db_id).zfill(4)
        reg_number = f"{year}{course_code}{four_digit_id}"
        
        # Update registration number
        update_query = "UPDATE applicants SET registration_number = %s WHERE id = %s;"
        cursor.execute(update_query, (reg_number, db_id))
    
    conn.commit()
    print(f"✅ Successfully inserted {len(test_data)} records")
    
    # Show summary
    cursor.execute("SELECT COUNT(*) FROM applicants;")
    total = cursor.fetchone()[0]
    print(f"Total records in database: {total}")
    
    cursor.close()
    conn.close()

except mysql.connector.Error as err:
    if err.errno == errorcode.ER_ACCESS_DENIED_ERROR:
        print("Database credentials are incorrect")
    elif err.errno == errorcode.ER_BAD_DB_ERROR:
        print("Database does not exist")
    else:
        print(f"Error: {err}")
except Exception as e:
    print(f"Unexpected error: {str(e)}")
