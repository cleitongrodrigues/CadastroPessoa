CREATE TABLE Pessoas(ID       Integer IDENTITY PRIMARY KEY,
                     Nome     Varchar(255)    NOT NULL,
                     Telefone Varchar(14));

CREATE TABLE Cidades(ID   Integer IDENTITY PRIMARY KEY,
                     Nome Varchar(255)     NOT NULL,
                     UF   Char(2));
--// CRIAR UMA TABELA DE CIDADES E IMPLEMENTAR UM CRUD PARA ELA
-- COM OS CAMPOS: ID   INTEIRO E IDENTITY, 
--                NOME VARCHAR(255) E NÃO NULO, 
--                UF   CHAR(2)