Create Database OnlineSMS;

CREATE TABLE users (
    user_id INT identity PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    email VARCHAR(100) NOT NULL,
    mobile VARCHAR(10) UNIQUE NOT NULL,
    gender VARCHAR(10),
    dob DATE,
    address TEXT,
    marital_status VARCHAR(20),
    hobbies VARCHAR(255),
    likes VARCHAR(255),
    dislikes VARCHAR(255),
    cuisines VARCHAR(255),
    sports VARCHAR(255),
    image VARCHAR(255),
    qualification VARCHAR(100),
    school VARCHAR(100),
    college VARCHAR(100),
    work_status VARCHAR(50),
    organization VARCHAR(100),
    designation VARCHAR(100),

);
use OnlineSMS;
select * from users;

 create table admins(
 admin_id int primary key identity(1,1),
 admin_name varchar(55) not null,
 admin_password varchar(55) not null
 );

 INSERT INTO admins (admin_name, admin_password)
VALUES 
('admin1', '12345'),
('admin2', 'admin@123');

 select * from users;

 DELETE FROM Users
WHERE user_id= 17;


 SELECT COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Users'

ALTER TABLE Users
ALTER COLUMN Mobile INT NOT NULL;

CREATE TABLE Messages
(
    MessageId INT IDENTITY(1,1) PRIMARY KEY,
    
    UserId INT NOT NULL,
    
    MessageText NVARCHAR(MAX) NOT NULL,
    
    SentAt DATETIME NOT NULL DEFAULT GETDATE(),
    
    CONSTRAINT FK_Messages_Users
    FOREIGN KEY (UserId) REFERENCES Users(user_id)
);

CREATE TABLE Messages (
    MessageId INT IDENTITY(1,1) PRIMARY KEY,
    SenderId INT NOT NULL,
    ReceiverId INT NOT NULL,
    MessageText NVARCHAR(120) NOT NULL,
    IsFriend BIT NOT NULL,
    SentAt DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Messages_Users
    FOREIGN KEY (SenderId)
    REFERENCES Users(User_id)
);
EXEC sp_rename 'Messages.MessageText', 'Text', 'COLUMN';


select * FROM Messages;

drop table Messages;

use OnlineSMS;

select * from FriendRequests;

DELETE FROM Friends
 
 select * from FriendRequests;

 select * from users;

 select * from Friends;

 
CREATE TABLE service
(
    ServiceId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceName NVARCHAR(100) NOT NULL,
    ServiceDescription NVARCHAR(500) NOT NULL
);
select * from Messages;

delete from Messages;


CREATE TABLE AddServices
(
    ServiceId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceName NVARCHAR(100) NOT NULL,
    ServiceDescription NVARCHAR(500) NOT NULL,
    ServicePrice DECIMAL(10,2) NOT NULL
);

CREATE TABLE Payments
(
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    ServiceId INT NOT NULL,
    PaymentMode NVARCHAR(50) NOT NULL,
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE()
);