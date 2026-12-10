import csv
import random
from datetime import datetime, timedelta

names = ["Иван", "Петр", "Сидор", "Максим", "Алексей"]
last_names = ["Иванов", "Петров", "Сидоров", "Максимов", "Алексеев"]
sur_names = ["Иванович", "Петрович", "Сидорович", "Максимович", "Алексеевич"]
cities = ["Гомель", "Минск", "Брест", "Гродно", "Витебск"]
countries = ["Беларусь", "Россия", "Казахстан"]

start_date = datetime(2015, 1, 1)
file_path = r"D:\CsvToDbApp\big_test.csv"

with open(file_path, "w", newline="", encoding="utf-8") as f:
    writer = csv.writer(f, delimiter=";")

    for i in range(1, 100001):
        if i % 100 == 0:
            if i % 200 == 0:
                row = ["НЕ_ДАТА", "Иван", "Иванов", "Иванович", "Гомель", "Беларусь"]
            else:
                row = ["01.01.2015", "Петр"]
        else:
            date = (start_date + timedelta(days=random.randint(0, 364))).strftime("%d.%m.%Y")
            row = [
                date,
                random.choice(names),
                random.choice(last_names),
                random.choice(sur_names),
                random.choice(cities),
                random.choice(countries)
            ]
        writer.writerow(row)

print(f"Файл {file_path} создан. Всего строк: 100 000 (из них ~1000 битых).")