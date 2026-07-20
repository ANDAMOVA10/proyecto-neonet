-- creacion de la base de datos
create database ANDAMOVA_TEC

--tabla de productos
create table PRODUCTOS (
ID int identity (1,1) primary key,
NOMBRE varchar (100) not null,
PRECIO decimal (12,2) not null,
STOCK int not null
)


--tabla de clientes
create table CLIENTES (
ID int identity (1,1) primary key,
NOMBRE varchar (100) not null,
EMAIL varchar (100) not null,
)


--tabla de ventas
create table VENTAS (
ID int identity (1,1) primary key,
FECHA datetime not null default getdate(),
CLIENTE_ID int not null,
constraint FK_VENTAS_CLIENTES foreign key (CLIENTE_ID) references CLIENTES (ID)
)

--tabla de los detalles de las ventas

create table DETALLES_VENTAS (
ID int identity (1,1) primary key,
VENTA_ID int not null,
PRODUCTO_ID int not null,
CANTIDAD int not null, 
PRECIO_UNITARIO decimal (12,2) not null,
constraint FK_DETALLE_VENTAS foreign key (VENTA_ID) references VENTAS (ID),
constraint FK_DETALLE_PRODUCTOS foreign key (PRODUCTO_ID) references PRODUCTOS(ID)
)


------------------insercion de datos en las tablas---------------------------

-- stock
insert into PRODUCTOS (NOMBRE, PRECIO, STOCK)
values 
('mouse', 750.00, 25),
('teclado', 1200.50, 400),
('procesador', 2500.00, 100),
('monitor', 4500.00, 1020),
('tarjeta de video', 9500.00, 38),
('memoria ram', 100000.00, 3)


--clientes
insert into CLIENTES (NOMBRE, EMAIL)
values
('Angel Morales', 'andamova@gmial.com'),
('Pedro Arce','parce@gmail.com'),
('Lisa Cortez','lisa@gmail.com'),
('Alejandra Andrade','ale@gmail.com')


--ventas
insert into VENTAS (FECHA, CLIENTE_ID) values (getdate(), 1)
insert into VENTAS (FECHA, CLIENTE_ID) values (getdate(), 2) 
insert into VENTAS (FECHA, CLIENTE_ID) values (getdate(), 3) 
insert into VENTAS (FECHA, CLIENTE_ID) values (getdate(), 4) 


--detalles de las ventas
insert into DETALLES_VENTAS (VENTA_ID, PRODUCTO_ID, CANTIDAD, PRECIO_UNITARIO) values (1, 1, 1, 750.00)
insert into DETALLES_VENTAS (VENTA_ID, PRODUCTO_ID, CANTIDAD, PRECIO_UNITARIO) values (2, 2, 10, 1200.50)
insert into DETALLES_VENTAS (VENTA_ID, PRODUCTO_ID, CANTIDAD, PRECIO_UNITARIO) values (3, 5, 5, 9500.00)
insert into DETALLES_VENTAS (VENTA_ID, PRODUCTO_ID, CANTIDAD, PRECIO_UNITARIO) values (4, 4, 8, 4500.00)


-----------------------------------------consultas--------------------------------------

--para ver que monto se vendio por cliente 
select CLIENTES.NOMBRE as CLIENTE, 
sum (DETALLES_VENTAS.CANTIDAD * DETALLES_VENTAS.PRECIO_UNITARIO) as TOTAL_VENDIDO from CLIENTES
inner join VENTAS on CLIENTES.ID = VENTAS.CLIENTE_ID
inner join DETALLES_VENTAS on VENTAS.ID = DETALLES_VENTAS.VENTA_ID
group by CLIENTES.NOMBRE
order by TOTAL_VENDIDO desc

--para ver los productos mas vendidos
select PRODUCTOS.NOMBRE as PRODUCTO, 
sum (DETALLES_VENTAS.CANTIDAD) as UNIDADES_VENDIDAS
from PRODUCTOS
inner join DETALLES_VENTAS on PRODUCTOS.ID = DETALLES_VENTAS.PRODUCTO_ID
group by PRODUCTOS.NOMBRE
order by UNIDADES_VENDIDAS desc
 
--para ver el stock
select PRODUCTOS.NOMBRE as PRODUCTO, PRODUCTOS.STOCK FROM PRODUCTOS

select * from CLIENTES
select * from VENTAS
select * from DETALLES_VENTAS
select * from PRODUCTOS



