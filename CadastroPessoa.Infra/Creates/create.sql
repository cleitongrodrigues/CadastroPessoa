CREATE TABLE Pessoas(ID       Integer      IDENTITY PRIMARY KEY,
                     Nome     Varchar(255) NOT NULL,
                     Telefone Varchar(14),
                     CidadeId Integer      NOT NULL,
                     CONSTRAINT PK_Pessoas         PRIMARY KEY (ID),
                     CONSTRAINT FK_Pessoas_Cidades FOREIGN KEY (CidadeId) REFERENCES Cidades(ID));

CREATE TABLE Cidades(ID   Integer      IDENTITY PRIMARY KEY,
                     Nome Varchar(255) NOT NULL,
                     UF   Char(2),
                     CONSTRAINT PK_Cidades PRIMARY KEY (ID));