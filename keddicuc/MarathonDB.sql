CREATE DATABASE MarathonDB;
GO

USE MarathonDB;
GO

CREATE SCHEMA maraton;
GO

CREATE TABLE maraton.futok (
    fid INT PRIMARY KEY IDENTITY(1,1),
    fnev NVARCHAR(100) NOT NULL,
    szulev INT NOT NULL,
    szulho INT NOT NULL,
    csapat NVARCHAR(100),
    ffi INT NOT NULL -- 1 = férfi, 0 = nő
);

CREATE TABLE maraton.eredmenyek (
    futo INT NOT NULL,
    kor INT NOT NULL,
    ido INT NOT NULL,
    PK INT NOT NULL,
    FK INT NOT NULL,
    PRIMARY KEY (futo, kor),
    FOREIGN KEY (futo) REFERENCES maraton.futok(fid) ON DELETE CASCADE
);
