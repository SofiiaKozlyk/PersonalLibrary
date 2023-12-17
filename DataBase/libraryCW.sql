create database libraryCW;
use libraryCW;
CREATE TABLE [Author]
(
 [id_author]  int not null primary key identity(1,1),
 [FirstName] nchar(50) not null constraint author_FirstName_format check (FirstName like '[А-я]%'),
 [LastName]  nchar(50) not null constraint author_LastName_format check (LastName like '[А-я]%'),
 [Birthday]   date not null,
 [Country]    nchar(50) not null constraint author_Country_format check (Country like '[А-я]%'),
);
CREATE TABLE [Publisher]
(
 [id_publisher] int not null primary key identity(1,1),
 [Name]         nchar(50) not null constraint publisher_Name_format check (Name like '[А-яA-z]%') unique,
 [Email]        nchar(50) not null constraint publisher_Email_format check (Email like '[A-z0-9]%@[A-z]%.[A-z]%') unique,
 [Country]      nchar(50) not null constraint publisher_Country_format check (Country like '[А-я]%'),
);
CREATE TABLE [Genre]
(
 [id_genre]    int not null primary key identity(1,1) ,
 [Name]        nchar(100) not null constraint genre_Name_format check (Name like '[А-я]%') unique,
 [Description] nchar(300) not null constraint genre_Description_format check (Description like '[А-я]%'),
);
CREATE TABLE [User]
(
 [id_user]          int not null primary key identity(1,1),
 [Login]			  nchar(50) not null constraint reader_Login_format check (Login like '[А-яA-z0-9]%') unique,
 [Password]			  nchar(50) not null,
 [FirstName]         nchar(50) not null constraint reader_FirstName_format check (FirstName like '[А-я]%'),
 [LastName]          nchar(50) not null constraint reader_LastName_format check (LastName like '[А-я]%') ,
 [Email]			  nchar(50) not null constraint reader_Email_format check (Email like '[A-z0-9]%@[A-z]%.[A-z]%') unique,
 [Birthday]           date not null,
 [RegistrationDate]	  date not null,
 [Status]			  nchar(50) not null,
);
CREATE TABLE [Book]
(
 [id_book]          int not null primary key identity(1,1),
 [Image]			nchar(300) not null,
 [Name]             nchar(100) not null constraint book_Name_format check (Name like '[А-яA-z0-9]%') unique,
 [Description]      nchar(1000) not null constraint book_Description_format check (Description like '[А-яA-z0-9]%'),
 [Language]         nchar(50) not null constraint book_Language_format check (Language like '[А-яA-z]%'),
 [PublicationYear] int not null,
 [id_genre]         int not null foreign key (id_genre) references dbo.Genre(id_genre) on delete cascade on update no action,
 [id_publisher]     int not null foreign key (id_publisher) references dbo.Publisher(id_publisher) on delete cascade on update no action,
 [id_author]        int not null foreign key (id_author) references dbo.Author(id_author) on delete cascade on update no action,
);
CREATE TABLE [AddBook]
(
 [id_user]        int not null foreign key (id_user) references [dbo].[User](id_user) on delete cascade on update cascade,
 [id_book]          int not null foreign key (id_book) references dbo.Book(id_book) on delete cascade on update cascade,
 [Status]			nchar(50) not null,	
);
Insert into [Author] ([FirstName], [LastName], [Birthday], [Country]) Values
('Андрій', 'Кокотюха', '17.11.1970', 'Україна'),
('Дарина', 'Гнатко', '22.10.1982', 'Україна'),
('Джоан', 'Роулінг', '31.07.1965', 'Англія'),
('Стівен', 'Кінг', '21.09.1947', 'США'),
('Ілларіон', 'Павлюк', '14.05.1980', 'Україна');
Select * from [Author];



Insert into [User] ([Login], [Password], [FirstName], [LastName], [Email], [Birthday], [RegistrationDate], [Status]) Values
('Sandra95', 'P@ssw0rd123', 'Олександра', 'Верниволя', 'vernivola@gmail.com', '20.03.1995', '22.06.2022', 'User');
Select * from [User];


Insert into [Publisher] ([Name], [Email], [Country]) Values
('Vivat', 'vivat@gmail.com', 'Україна'),
('КСД', 'ksd@gmail.com', 'Україна'),
('Felicity', 'felicity@gmail.com', 'Україна'),
('Афіна', 'athena@gmail.com', 'Україна'),
('Сяйво', 'syayvo@gmail.com', 'Україна');
Select * from [Publisher];
Insert into [Genre] ([Name], [Description]) Values
('Фантастика', 'Жанр художніх творів, в якому за допомогою додавання вигаданих уявних елементів створюється світ, відмінний від реального світу.'),
('Фентезі', 'Жанр сучасного мистецтва, дія якого відбувається у вигаданому світі, де чудеса і вигадка нашого світу є реальністю.'),
('Трилер', 'Жанр, в якому специфічні засоби повинні викликати у читачів почуття співпереживання, пов''язане з емоціями тривожного очікування,
невизначеності, хвилювання чи страху.'),
('Любовний роман', 'Жанр, в якому описується кохання між чоловіком і жінкою.'),
('Детектив', 'Різновид творів масової літератури, в яких розкривається певна таємниця, пов''язана зі злочином.');
Select * from [genre];


Insert into [Book] ([Image], [Name], [Description], [Language], [PublicationYear], [id_genre], [id_publisher], [id_author]) Values
('Images/harri-potter-i-filosofskyi-kamin.png', 'Гаррі Поттер і філософський камінь', 'Сирота на ім''я Гаррі живе під сходами у будинку дядька ті тітоньски Дурслі. 
Він поки що не знає, як потрапити на платформу дев''ять і три чверті, користуватися чарівною паличкою, та літати на мітлі. 
Але одного разу до нього прилетить сова із загаднковим листом, який запрошує його до навчання у Школі Чарів та Чаклунства, 
і з того дня його життя докорінно зміниться...
Варто було лише потрапити до магічного світу, як непоказний сором''язливий хлопець стає у центрі уваги, бо він, виявляється,
Хлопчик-який-вижив.
Тепер на юного чарівника чекають захопливі пригоди у Гоґвортсі, справжні друзі та смертельна небезпека від давнього ворога 
його сім''ї. Чи стане йому до снаги боротьба зі злими чарами?..', 'Українська', '2017', '2', '1', '3');
Insert into [Book] ([Image], [Name], [Description], [Language], [PublicationYear], [id_genre], [id_publisher], [id_author]) Values
('Images/Kyiv_detective_Life_is_at_stake.png', 'Київська сищиця. Життя на карту', 'Чи може жінка щось тямити у слідстві? 
На початку ХХ століття мало хто відповів би ствердно. 
Тому ніхто не хотів слухати молоду вдову Анну Вольську. Поліція була певна: смерть Івана Вольського — нещасний випадок. 
Та Анна знала: це вбивство. Іван саме розслідував серію загадкових самогубств, але хтось намагався прикрити справу і знищити 
свідків. Анна вирішує продовжити розслідування чоловіка. На її боці — віддана покоївка Христина, авантюристка Роза і репортер 
Гліб Коваленко. Проти неї — таємна спільнота вбивць і продажні поліцейські чиновники. Анна виявляє картярський клуб, де гравці 
ставлять на кін власні життя, а отже, впритул наближається до викриття таємного товариства убивць. Однак раптом виявляється: 
сліди ведуть у протилежний бік...', 'Українська', '2021', '5', '5', '1'),
('Images/Diary_of_a_hopelessly_doomed_woman.png', 'Щоденник безнадійно приреченої', 'Євгенія, Женя, Єуженія… Її по-різному 
називали упродовж останніх трьох років Другої світової 
війни, поки вона долала важкий шлях, який довелося пройти від рідного українського села до Польщі, з Польщі до Німеччини й назад. 
Євгенія Скриль вижила під час Голодомору, її сім’я зазнала утисків з боку комуністів, пізніше у пам’яті закарбувалась жорстокість 
німецьких нацистів. Козацьке коріння, прагнення волі й доброта людей дали Євгенії змогу вибратися живою з двох таборів смерті, а 
також пізнати справжнє кохання серед страждань і зради. Однак чи судилося їй разом з коханим чоловіком подолати всі перепони? Про 
це розкажуть сторінки щоденника.', 'Українська', '2023', '4', '2', '2'),
('Images/11_22_63.png', '11/22/63', '22 листопада 1963 року — дата вбивства Джона Кеннеді. Пролунали три постріли — і світ змінився назавжди.
Сьогодення. Дізнавшись, що в барі його приятеля розташований портал до 1958 року, звичайний шкільний учитель Джейк Еппінг не може 
опиратися спокусі почати нове життя у рок-н-рольні часи Елвіса Преслі. Хіба гостю з майбутнього важко познайомитися з відлюдником 
Лі Гарві Освальдом і завадити йому вбити президента? Та чи варто гратися з минулим? Яким буде світ, де Кеннеді виживе?', 
'Українська', '2012', '1', '3', '4'),
('Images/I_see_you_are_interested_in_the_dark.png', 'Я бачу, вас цікавить пітьма', 'Київського кримінального психолога Андрія Гайстера 
відправляють консультантом у богом забуте 
селище Буськів Сад. Зимової ночі там зникла маленька дівчинка. А ще там водиться Звір — серійний маніяк, убивств якого тамтешні 
мешканці воліють не помічати... У цьому проклятому селищі, де все по колу і всі живуть життям, яке ненавидять, розслідування постійно 
заходить у глухий кут. Андрій вірить, що загублена дівчинка, попри все, жива і він її знайде. Але нікому, крім нього, це не потрібно.
«Я бачу, вас цікавить пітьма» — історія про непробивну людську байдужість і пітьму всередині нас. Про чесність із собою й ціну, яку ми 
готові заплатити за забуття. Про гріхи, що матеріалізуються, і спокуту, дорожчу за спокій.', 'Українська', '2020', '3', '4', '5');
Select * from [book];

--SELECT Book.* FROM Book INNER JOIN Genre ON Genre.id_genre = Book.id_genre INNER JOIN Author ON Author.id_author = Book.id_author 
--INNER JOIN Publisher ON Publisher.id_publisher = Book.id_publisher  where Genre.Name='Трилер'    ORDER BY Book.Name ASC;

Insert into [AddBook] ([id_user], [id_book], [Status]) Values
('1', '1', 'Читаю');
--('3', '1', 'Читаю'),
--('2', '2', 'Заплановане'),
--('3', '5', 'Прочитане'),
--('4', '2', 'Заплановане'),
--('5', '4', 'Покинуте'),
--('5', '3', 'Улюблене');
Select * from [AddBook];
Delete from AddBook where id_user = 2 and id_book = 2 and Status = 'Покинуте';



Create proc procAddAuthor @firstName nchar(50), @lastName nchar(50), @birthday date, @country nchar(50) as
Insert into [Author] ([FirstName], [LastName], [Birthday], [Country]) Values
(@firstName, @lastName, @birthday, @country);


Create proc procAddPublisher @name nchar(50), @email nchar(50), @country nchar(50) as
Insert into [Publisher] ([Name], [Email], [Country]) Values
(@name, @email, @country);



Create proc procAddGenre @name nchar(100), @description nchar(300) as
Insert into [Genre] ([Name], [Description]) Values
(@name, @description);



Create proc procAddBook @image nchar(300), @name nchar(100), @description nchar(1000), @language nchar(50), 
@publicationYear int, @idGenre int, @idPublisher int, @idAuthor int as
Insert into [Book] ([Image], [Name], [Description], [Language], [PublicationYear], [id_genre], [id_publisher], [id_author]) Values
(@image, @name, @description, @language, @publicationYear, @idGenre, @idPublisher, @idAuthor);




Create proc procAddUser	@login nchar(50), @password nchar(50), @firstName nchar(50), @lastName nchar(50), @email nchar(50), @birthday date, @registrationDate date as
Insert into [User] ([Login], [Password], [FirstName], [LastName], [Email], [Birthday], [RegistrationDate], [Status]) Values
(@login, @password, @firstName, @lastName, @email, @birthday, @registrationDate, 'User');











Insert into [User] ([Login], [Password], [FirstName], [LastName], [Email], [Birthday], [RegistrationDate], [Status]) Values
('Richi', 'ivy@richi04', 'Річард', 'Айві', 'ivy@gmail.com', '14.04.1970', '23.08.2023', 'Admin');
Select * from [User];


Alter proc procTopUsers as
SELECT Top 3 [User].id_user as [Id], Count([AddBook].id_book) AS [Count] FROM [User] INNER JOIN [AddBook] ON [User].id_user = [AddBook].id_user 
GROUP BY [User].id_user ORDER BY Count([AddBook].id_book) DESC;
exec procTopUsers

Alter proc procTopBook as
SELECT  [Book].id_book as [Id], Count([AddBook].id_user) AS [Count] FROM [Book] INNER JOIN [AddBook] ON [Book].id_book = [AddBook].id_book 
GROUP BY [Book].id_book ORDER BY Count([AddBook].id_user) DESC;
exec procTopBook