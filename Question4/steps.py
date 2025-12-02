#%%
import requests
from bs4 import BeautifulSoup as soup
import csv
from datetime import datetime

# %%
file_path = r"C:\Users\hussa\Desktop\Adv Prog\20065768 CA1\Websites\hotel1.html"
with open(file_path, "r", encoding="utf-8") as f:
    html_content = f.read()

print(html_content)
# %%
soupobj = soup(html_content, "html.parser")
# %%
rooms = []
for name in soupobj.find_all("div", class_="room-details"):
    rooms.append(name)


# %%
for room in rooms:
    print(room)
# %%
print(len(rooms))
# %%
print(rooms)
# %%
room_info_list = []

for room in rooms:  # 'rooms' is your list of <div class="room-details">
    room_data = soup(str(room), "html.parser")

    name = room_data.find("h2").get_text(strip=True)
    price = room_data.find("p", class_="price").get_text(strip=True)
    details = room_data.find("p", class_="details").get_text(strip=True)

    feature_tags = room_data.find_all("li")
    features = [f.get_text(strip=True) for f in feature_tags]

    room_info = {
        "name": name,
        "price": price,
        "details": details,
        "features": features
    }

    room_info_list.append(room_info)
# %%
for r in room_info_list:
    print(r)
# %%
