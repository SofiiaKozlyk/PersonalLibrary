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
