from bs4 import BeautifulSoup
import csv
import os
from datetime import datetime

def extract_room_data(file_path):
    """Extract room info (name, price, details, features) from a hotel HTML file."""

    # Read file
    with open(file_path, "r", encoding="utf-8") as f:
        html_content = f.read()

    soupobj = BeautifulSoup(html_content, "html.parser")

    # print(len(soupobj))

    room_info_list = []

    # Find all room blocks
    rooms = soupobj.find_all("div", class_="room-details")

    # print(len(rooms))

    # Extract details from each room
    for room in rooms:
        room_data = BeautifulSoup(str(room), "html.parser")

        name = room_data.find(class_="room-name").get_text(strip=True)
        price = room_data.find("p", class_="price").get_text(strip=True)
        details = room_data.find("p", class_="details").get_text(strip=True)

        features = [li.get_text(strip=True) for li in room_data.find_all("li")]

        room_info_list.append({
            "name": name,
            "price": price,
            "details": details,
            "features": features
        })

    return room_info_list

def export_rooms_to_csv(hotel1_rooms, hotel2_rooms):
    # Prepare output folder
    output_dir = r"C:\Users\hussa\Desktop\Adv Prog\20065768 CA1\Question4\CSV ouput Question 4"
    os.makedirs(output_dir, exist_ok=True)

    # Create timestamp filename
    timestamp = datetime.now().strftime("%d-%m-%H-%M-%S")
    filename = f"rooms_{timestamp}.csv"
    filepath = os.path.join(output_dir, filename)

    # CSV headings
    headers = ["Hotel", "Name", "Price", "Details", "Features"]

    # Write CSV
    with open(filepath, "w", newline="", encoding="utf-8") as csvfile:
        writer = csv.writer(csvfile)

        # Write heading row
        writer.writerow(headers)

        writer.writerow(["--- HOTEL 1 Data---"])  
        writer.writerow([])                 # blank line

        for room in hotel1_rooms:
            writer.writerow([
                room["name"],
                room["price"],
                room["details"],
                ", ".join(room["features"])
            ])

        # Add separation before Hotel 2
        writer.writerow([])                 # blank line
        writer.writerow(["--- HOTEL 2 Data---"])  # clear separator
        writer.writerow([])                 # blank line

        # --------------------
        # HOTEL 2 DATA
        # --------------------
        for room in hotel2_rooms:
            writer.writerow([
                room["name"],
                room["price"],
                room["details"],
                ", ".join(room["features"])
            ])

    print(f"CSV file created at:\n{filepath}")


hotel1_path = r"C:\Users\hussa\Desktop\Adv Prog\20065768 CA1\hotel1.html"
hotel1_rooms = extract_room_data(hotel1_path)
# print("Hotel 1 Rooms:", hotel1_rooms)

hotel2_path = r"C:\Users\hussa\Desktop\Adv Prog\20065768 CA1\hotel2.html"
hotel2_rooms = extract_room_data(hotel2_path)
# print("\n\nHotel 2 Rooms:", hotel2_rooms)
# print(len(hotel2_rooms))


export_rooms_to_csv(hotel1_rooms, hotel2_rooms)