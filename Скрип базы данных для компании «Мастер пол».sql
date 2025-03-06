create table types_material (
    id_type serial4 primary key,
    type_name varchar not null,
    percent_defect_material float not null    
);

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