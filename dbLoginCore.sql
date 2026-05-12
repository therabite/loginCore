create database loginCore;
use loginCore;

create table Cliente(
Id int auto_increment primary key,
Nome varchar(50) not null,
Nascimento datetime not null,
sexo char(1),
CPF varchar(11) not null,
Telefone varchar(14) not null,
Email varchar(50) not null,
Senha varchar(8) not null,
confirmacaoSenha varchar(8) not null,
situacao char(1) not null
);

create table colaborador(
id int auto_increment primary key,
nome varchar(50) not null,
email varchar(50) not null,
senha varchar(8) not null,
tipo varchar(8) not null
);
