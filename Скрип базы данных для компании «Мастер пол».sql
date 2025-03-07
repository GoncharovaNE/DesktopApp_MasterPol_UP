create table types_material (
    id_type serial4 primary key,
    type_name varchar not null,
    percent_defect_material float not null    
);

INSERT INTO public.types_material (type_name,percent_defect_material) VALUES
	 ('Тип материала 1',0.1),
	 ('Тип материала 2',0.95),
	 ('Тип материала 3',0.28),
	 ('Тип материала 4',0.55),
	 ('Тип материала 5',0.34);


create table history_changes_amount_materials (
    id_history serial4 primary key,
    prev_value numeric not null,
    curr_value numeric not null,
    date_change date not null
);

create table materials (
    id_material serial4 primary key,
    id_type int not null, 
    title varchar not null,
    quantity_per_package int not null,
    history_changes_amount_material int not null,
    unit_of_measurement varchar not null,
    description varchar,
    picture varchar,
    cost numeric not null,
    quantity_in_stock int not null,
    minimum_allowed_quantity int not null,
    constraint material_type_material_fk foreign key (id_material) references types_material(id_type),
    constraint material_history_changes_fk foreign key (history_changes_amount_material) references history_changes_amount_materials(id_history)
);

create table types_product (
    id_type serial4 primary key,
    type_name varchar not null,
    product_type_coefficient float not null
);

INSERT INTO public.types_product (type_name,product_type_coefficient) VALUES
	 ('Ламинат',2.35),
	 ('Массивная доска',5.15),
	 ('Паркетная доска',4.34),
	 ('Пробковое покрытие',1.5);


create table history_changes_minimum_cost_partner (
    id_history serial4 primary key,
    prev_value numeric not null,
    curr_value numeric not null,
    date_change date not null
);

create table products (
    id_product serial4 primary key,
    article int not null, 
    type_product int not null, 
    title varchar not null,
    description varchar,
    picture varchar,
    minimum_cost_for_partner numeric not null,
    history_changes_minimum_cost_partner int,
    package_size_length_width_height varchar,
    weight_without_packaging int,
    weight_with_packaging int,
    quality_certificate_scanned_document varchar,
    standard_number bigint,
    production_time time,
    cost_price numeric,
    workshop_number int,
    number_people_production int,
    constraint product_type_product_fk foreign key (type_product) references types_product(id_type),
    constraint product_history_changes_fk foreign key (history_changes_minimum_cost_partner) references history_changes_minimum_cost_partner(id_history)
);

INSERT INTO public.products (article,type_product,title,description,picture,minimum_cost_for_partner,
package_size_length_width_height,weight_without_packaging,weight_with_packaging,
quality_certificate_scanned_document,production_time,cost_price,workshop_number,number_people_production) VALUES
	 (8758385,3,'Паркетная доска Ясень темный однополосная 14 мм','','',4456.9,'',NULL,NULL,'',NULL,NULL,NULL,NULL),
	 (8858958,3,'Инженерная доска Дуб Французская елка однополосная 12 мм','','',7330.99,'',NULL,NULL,'',NULL,NULL,NULL,NULL),
	 (7750282,1,'Ламинат Дуб дымчато-белый 33 класс 12 мм','','',1799.33,'',NULL,NULL,'',NULL,NULL,NULL,NULL),
	 (7028748,1,'Ламинат Дуб серый 32 класс 8 мм с фаской','','',3890.41,'',NULL,NULL,'',NULL,NULL,NULL,NULL),
	 (5012543,4,'Пробковое напольное клеевое покрытие 32 класс 4 мм','','',5450.59,'',NULL,NULL,'',NULL,NULL,NULL,NULL);


create table materials_products (
    id serial4 primary key,
    product int not null, 
    material int not null,
    number_of_materials int not null,
    constraint product_materials_products_fk foreign key (product) references products(id_product) on delete cascade,
    constraint material_materials_products_fk foreign key (material) references materials(id_material) on delete cascade
);

create table types_partner (
    id_type serial4 primary key,
    type_name varchar not null    
);

INSERT INTO public.types_partner (type_name) VALUES
	 ('ЗАО'),
	 ('ООО'),
	 ('ПАО'),
	 ('ОАО');


create table partners (
    id_partner serial4 primary key,
    type_partner int not null, 
    title varchar not null,
    partner_legal_address varchar not null,
    inn bigint not null,
    director varchar not null,
    phone varchar not null,
    email varchar not null,
    logo varchar,
    rating int not null,
    constraint partner_type_partner_fk foreign key (type_partner) references types_partner(id_type)
);

INSERT INTO public.partners (type_partner,title,partner_legal_address,inn,director,phone,email,logo,rating) VALUES
	 (1,'База Строитель','652050, Кемеровская область, город Юрга, ул. Лесная, 15','2222455179','Иванова Александра Ивановна','493 123 45 67','aleksandraivanova@ml.ru','',7),
	 (2,'Паркет 29','164500, Архангельская область, город Северодвинск, ул. Строителей, 18','3333888520','Петров Василий Петрович','987 123 56 78','vppetrov@vl.ru','',7),
	 (3,'Стройсервис','188910, Ленинградская область, город Приморск, ул. Парковая, 21','4440391035','Соловьев Андрей Николаевич','812 223 32 00','ansolovev@st.ru','',7),
	 (4,'Ремонт и отделка','143960, Московская область, город Реутов, ул. Свободы, 51','1111520857','Воробьева Екатерина Валерьевна','444 222 33 11','ekaterina.vorobeva@ml.ru','',5),
	 (1,'МонтажПро','309500, Белгородская область, город Старый Оскол, ул. Рабочая, 122','5552431140','Степанов Степан Сергеевич','912 888 33 33','stepanov@stepan.ru','',10);
	 


create table places_of_sale (
    id serial4 primary key,
    partner int not null,
    address varchar not null,
    constraint partner_places_of_sale_fk foreign key (partner) references partners(id_partner) on delete cascade
);

create table partners_products (
    id serial4 primary key,
    product int not null, 
    partner int not null,
    number_of_products int not null,
    date_of_sale date not null,
    constraint product_partners_products_fk foreign key (product) references products(id_product) on delete cascade,
    constraint partner_partners_products_fk foreign key (partner) references partners(id_partner) on delete cascade
);

INSERT INTO public.partners_products (product,partner,number_of_products,date_of_sale) values
(1,	1,	15500   ,'2023-03-23'),
(3,	1,	12350	,'2023-12-18'),
(4,	1,	37400	,'2024-06-07'),
(2,	2,	35000	,'2022-12-02'),
(5,	2,	1250	,'2023-05-17'),
(3,	2,	1000	,'2024-06-07'),
(1,	2,	7550	,'2024-07-01'),
(1,	3,	7250	,'2023-01-22'),
(2,	3,	2500	,'2024-07-05'),
(4,	4,	59050	,'2023-03-20'),
(3,	4,	37200	,'2024-03-12'),
(5,	4,	4500	,'2024-05-14'),
(3,	5,	50000	,'2023-09-19'),
(4,	5,	670000	,'2023-11-10'),
(1,	5,	35000	,'2024-04-15'),
(2,	5,	25000	,'2024-06-12');


	
create table staff (
    id_staff serial4 primary key,
    fio varchar not null, 
    birthday date not null,
    passport_series int not null,
    passport_number int not null,
    date_of_issue date not null,
    issued_by_whom varchar not null,
    personal_account bigint not null,
    name_bank varchar not null,
    bic bigint not null,
    inn bigint not null,
    kpp bigint not null,
    k_s bigint not null,
    having_family bool,
    health_status varchar
);

create table types_suppliers (
    id_type serial4 primary key,
    type_name varchar not null    
);

create table suppliers (
    id_supplier serial4 primary key,
    type_suppliers int not null, 
    title varchar not null,
    inn bigint not null,
    constraint suppliers_type_suppliers_fk foreign key (type_suppliers) references types_suppliers(id_type)
);

create table supply_history_materials (
    id serial4 primary key,
    supplier int not null, 
    material int not null,
    number_of_material int not null,
    date_of_sale date not null,
    constraint material_supply_history_materials_fk foreign key (material) references materials(id_material) on delete cascade,
    constraint supplier_supply_history_materials_fk foreign key (supplier) references suppliers(id_supplier) on delete cascade
);