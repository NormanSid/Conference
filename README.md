# Справка по обращениям

## 1. Работа с элементами управления WPF (UI)

## .ItemsSource
Что делает: Привязывает коллекцию данных (список, массив) к элементу управления, который отображает список (ListBox, ComboBox, DataGrid и др.).

Когда пишется: При загрузке данных в интерфейс.

Пример:

csharp
lb_Hotels.ItemsSource = hotels; // ListBox показывает список отелей

cb_Masters.ItemsSource = masters; // ComboBox заполняется мастерами

## .SelectedItem
Что делает: Возвращает выбранный объект в списке (тип object). Используется для получения того, что пользователь выбрал в ListBox, ComboBox.

Когда пишется: В обработчиках событий выбора (SelectionChanged, MouseDoubleClick).

Пример:

csharp
if (lb_Hotels.SelectedItem is Hotel hotel)
{
    // работаем с выбранным отелем
}

## .SelectedIndex
Что делает: Возвращает индекс (номер) выбранного элемента в списке (начиная с 0). Или позволяет установить выбранный элемент по индексу.

Когда пишется: Когда нужно программно выбрать элемент (например, установить первый элемент по умолчанию).

Пример:

csharp
cb_Masters.SelectedIndex = 0; // выбираем первого мастера

if (cb_Masters.SelectedIndex == -1) // ничего не выбрано

## .Text (у TextBox, PasswordBox)
Что делает: Возвращает или задаёт введённый текст в текстовом поле.

Когда пишется: При получении данных от пользователя или при установке значения по умолчанию.

Пример:

csharp
string name = tb_ClientName.Text; // получить имя

tb_ClientName.Text = "Иван"; // установить текст

## .IsChecked (у RadioButton, CheckBox)
Что делает: Возвращает true, если элемент выбран (отмечен), иначе false. Может быть bool? (nullable).

Когда пишется: При проверке способа оплаты, согласия и т.д.

Пример:

csharp
if (rb_Cash.IsChecked == true) { /* оплата наличными */ }

## .SelectedDate (у Calendar, DatePicker)
Что делает: Возвращает выбранную дату (тип DateTime?). Если дата не выбрана — null.

Когда пишется: При выборе даты для записи.

Пример:

csharp
DateTime? selectedDate = calendar.SelectedDate;

if (selectedDate.HasValue) { /* используем дату */ }

## Что такое .TimeOfDay?
Просто: это время из полной даты (часы, минуты, секунды).

Зачем: Когда тебе нужно только время, а не дата (например, 10:00, а не 12.06.2026 10:00).

Пример:

csharp
DateTime appointment = new DateTime(2026, 06, 12, 10, 00, 0);

TimeSpan time = appointment.TimeOfDay; // 10:00

## 2. LINQ и работа с коллекциями

## .Where()
Что делает: Фильтрует коллекцию по условию (возвращает только те элементы, которые удовлетворяют условию).

Где используется: LINQ to Objects, Entity Framework (запросы к БД).

Пример:

csharp
var freeSlots = slots.Where(s => s.IsFree);

var users = db.Users.Where(u => u.Role == "Admin");

## .Select()
Что делает: Преобразует каждый элемент коллекции в новый вид (проекция). Например, из объекта Review создаёт строку для отображения.

Пример:

csharp
var names = users.Select(u => u.Name); // берём только имена

var reviewItems = reviews.Select(r => new ReviewListItem(r));

## .FirstOrDefault()
Что делает: Возвращает первый элемент коллекции, удовлетворяющий условию, или null (для ссылочных типов) / значение по умолчанию (для значимых), если таких элементов нет.

Пример:

csharp
var user = db.Users.FirstOrDefault(u => u.Login == login);

if (user != null) { /* пользователь найден */ }

## Что такое .ToList()?
Просто: превращает результат запроса в обычный список, с которым можно работать дальше.

Пример:

csharp
List<Hotel> hotels = db.Hotels.ToList(); // теперь это список

## Что такое .ToHashSet()?
Просто: превращает список в множество — коллекцию, в которой все элементы уникальны и очень быстро ищутся.

Зачем: Например, чтобы быстро проверить, занят ли слот.

Пример:

csharp
var busySlots = appointments.Select(a => a.Time).ToHashSet();

if (busySlots.Contains(time)) { /* занято */ }

## Что такое .Contains()?
Просто: проверяет, есть ли элемент внутри коллекции или подстрока внутри строки.

Пример:

csharp
if (hotelName.Contains("Москва")) { /* отель в Москве */ }

if (busySlots.Contains(currentTime)) { /* слот занят */ }

## Что такое .Add()?
Просто: добавляет элемент в коллекцию или новую запись в БД.

Пример:

csharp
myList.Add(newItem); // добавить в список

db.Appointments.Add(newAppointment); // добавить в БД

## Что такое .Update()?
Просто: помечает объект как изменённый, чтобы сохранить его в БД.

Пример:

csharp
db.Seats.Update(seat); // меняем состояние места

db.SaveChanges(); // применяем изменения

## Что такое string.IsNullOrEmpty()?
Просто: проверяет, пустая ли строка или null.

Пример:

csharp
if (string.IsNullOrEmpty(name))
{
    MessageBox.Show("Введите имя");
}

## Что такое string.IsNullOrWhiteSpace()?
Просто: проверяет, пустая ли строка, или состоит только из пробелов.

Пример:

csharp
if (string.IsNullOrWhiteSpace(comment))
{
    // комментарий не может быть "   " (пробелы)
}

## Что такое string.Empty?
Просто: пустая строка "".

Пример:

csharp
string message = string.Empty; // message = ""

## Что такое .TryParse()?
Просто: пытается превратить строку в число (или дату). Если не получится — не падает, а возвращает false.

Пример:

csharp
if (int.TryParse(tb_Age.Text, out int age))
{
    // успешно, age = число
}
else
{
    MessageBox.Show("Введите число");
}

## Что такое .Parse()?
Просто: превращает строку в число, но если не получится — падает с ошибкой.

Пример:

csharp
int price = int.Parse("1500"); // работает
int bad = int.Parse("abc"); // ошибка!

## Что такое .Include()?
Просто: подгружает связанные данные (когда берёшь из БД). Без этого у тебя будут null.

Пример:

csharp
var combo = db.Combos.Include(c => c.Dishes).FirstOrDefault(c => c.Id == id);
// у combo теперь есть список блюд

## Что такое .Count (свойство)
Просто: количество элементов в коллекции.

Пример:

csharp
int count = myList.Count; // сколько элементов


## Теперь соберём всё в одну историю:

### Ты пишешь приложение для записи к врачу.

Загружаешь список врачей → listBox.ItemsSource = doctors

Пользователь выбирает врача → var doctor = listBox.SelectedItem

Пользователь вводит имя → string name = tb_Name.Text

Пользователь выбирает дату → DateTime date = calendar.SelectedDate.Value

Ты проверяешь, что имя не пустое → if (string.IsNullOrWhiteSpace(name))

Пытаешься превратить строку в число → int.TryParse(...)

Проверяешь, не занято ли время → var busy = appointments.Select(a => a.Time).ToHashSet(); if (!busy.Contains(time))

Сохраняешь запись в БД → db.Appointments.Add(appointment); db.SaveChanges();
