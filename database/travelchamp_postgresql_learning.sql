-- TravelChamp PostgreSQL learning examples
-- These examples use the schema created by EF Core. Table names are lower-case
-- and EF Core's .NET property names are quoted where PostgreSQL would otherwise
-- fold unquoted identifiers to lower-case.
-- This file is separate from the application's normal EF/LINQ data access.

\set ON_ERROR_STOP on

-- Learning example: read-only view.
CREATE OR REPLACE VIEW travelchamp.reservation_summary AS
SELECT
    r."Id" AS reservation_id,
    r."Status" AS status,
    c."Id" AS client_id,
    concat_ws(' ', c."FirstName", c."LastName") AS client_name,
    t."Id" AS trip_id,
    t."Destination" AS destination,
    t."TripDate" AS trip_date,
    d."Id" AS departure_id,
    d."DepartureTime" AS departure_time
FROM travelchamp.reservations AS r
JOIN travelchamp.clients AS c ON c."Id" = r."ClientId"
JOIN travelchamp.departures AS d ON d."Id" = r."DepartureId"
JOIN travelchamp.trips AS t ON t."Id" = d."TripId";

COMMENT ON VIEW travelchamp.reservation_summary IS
    'Learning example: read-only reservation/trip report assembled in PostgreSQL.';

-- Learning example: PostgreSQL procedure. PostgreSQL procedures are called with CALL.
-- The application workflow should normally be implemented in C#.
CREATE OR REPLACE PROCEDURE travelchamp.archive_trips_before(p_cutoff date)
LANGUAGE plpgsql
AS $$
DECLARE
    v_archived_count integer;
BEGIN
    IF p_cutoff > (CURRENT_DATE - INTERVAL '18 months') THEN
        RAISE EXCEPTION 'The cutoff date must be older than eighteen months.'
            USING ERRCODE = 'P0001';
    END IF;

    IF EXISTS (
        SELECT 1
        FROM travelchamp.trips AS t
        JOIN travelchamp.departures AS d ON d."TripId" = t."Id"
        JOIN travelchamp.reservations AS r ON r."DepartureId" = d."Id"
        WHERE t."TripDate" < p_cutoff
    ) THEN
        RAISE EXCEPTION 'A trip with reservations cannot be archived by this simplified learning procedure.'
            USING ERRCODE = 'P0001';
    END IF;

    WITH moved AS (
        INSERT INTO travelchamp.trip_archives (
            "Id",
            "TripDate",
            "Destination",
            "GuideId",
            "BusId",
            "MealTime",
            "ReturnTime",
            "PromotionalPhotoPath",
            "Notes"
        )
        SELECT
            t."Id",
            t."TripDate",
            t."Destination",
            t."GuideId",
            t."BusId",
            t."MealTime",
            t."ReturnTime",
            t."PromotionalPhotoPath",
            t."Notes"
        FROM travelchamp.trips AS t
        WHERE t."TripDate" < p_cutoff
        ON CONFLICT ("Id") DO NOTHING
        RETURNING "Id"
    )
    SELECT count(*) INTO v_archived_count
    FROM moved;

    DELETE FROM travelchamp.trips AS t
    WHERE t."TripDate" < p_cutoff
      AND EXISTS (
          SELECT 1
          FROM travelchamp.trip_archives AS a
          WHERE a."Id" = t."Id"
      );

    RAISE NOTICE 'Archived % trip(s).', v_archived_count;
END;
$$;

COMMENT ON PROCEDURE travelchamp.archive_trips_before(date) IS
    'Learning example; the final application workflow will be implemented in C#.';

-- Examples:
-- SELECT * FROM travelchamp.reservation_summary
-- WHERE trip_date >= CURRENT_DATE
-- ORDER BY trip_date, departure_time;
--
-- CALL travelchamp.archive_trips_before(DATE '2024-01-01');

-- ============================================================================
-- PostgreSQL table-creation and data-insertion reference
-- ============================================================================
-- This section is intentionally independent of EF Core. It adapts the legacy
-- Oracle course schema to PostgreSQL in a separate travelchamp_learning schema.
-- It may be rerun on an otherwise disposable database.

DROP SCHEMA IF EXISTS travelchamp_learning CASCADE;
CREATE SCHEMA travelchamp_learning;

CREATE TABLE travelchamp_learning.carriers (
    id integer PRIMARY KEY,
    code varchar(20) NOT NULL,
    name varchar(100) NOT NULL,
    contact_name varchar(100),
    phone varchar(30),
    address varchar(150),
    city varchar(100),
    postal_code varchar(20) NOT NULL
);

CREATE TABLE travelchamp_learning.buses (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    serial_number varchar(30) NOT NULL UNIQUE,
    make varchar(100) NOT NULL,
    manufacture_year smallint NOT NULL,
    seat_count smallint NOT NULL,
    carrier_id integer NOT NULL REFERENCES travelchamp_learning.carriers(id)
);

CREATE TABLE travelchamp_learning.guides (
    id integer PRIMARY KEY,
    name varchar(100) NOT NULL,
    phone varchar(30),
    is_administrator boolean NOT NULL DEFAULT false,
    UNIQUE (name, phone)
);

CREATE TABLE travelchamp_learning.clients (
    id integer PRIMARY KEY,
    last_name varchar(100) NOT NULL,
    first_name varchar(100),
    phone varchar(30),
    email varchar(255) UNIQUE,
    password_legacy_note varchar(255),
    address varchar(150),
    city varchar(100),
    postal_code varchar(20),
    responsible_client_id integer REFERENCES travelchamp_learning.clients(id)
);

CREATE TABLE travelchamp_learning.trips (
    id integer PRIMARY KEY,
    trip_date date NOT NULL,
    destination varchar(100) NOT NULL,
    guide_id integer REFERENCES travelchamp_learning.guides(id),
    meal_time time,
    return_time time,
    bus_id integer REFERENCES travelchamp_learning.buses(id),
    promotional_photo_path varchar(500),
    notes varchar(2000),
    UNIQUE (trip_date, guide_id)
);

CREATE TABLE travelchamp_learning.departures (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    trip_id integer NOT NULL REFERENCES travelchamp_learning.trips(id),
    departure_time time NOT NULL,
    location varchar(150),
    UNIQUE (trip_id, departure_time)
);

CREATE TABLE travelchamp_learning.reservations (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    client_id integer NOT NULL REFERENCES travelchamp_learning.clients(id),
    departure_id integer NOT NULL REFERENCES travelchamp_learning.departures(id),
    number_of_days smallint,
    deposit_amount numeric(10,2),
    total_cost numeric(10,2),
    return_bus_reference varchar(100),
    room_reference varchar(100),
    UNIQUE (client_id, departure_id)
);

CREATE TABLE travelchamp_learning.trip_archives (
    LIKE travelchamp_learning.trips INCLUDING ALL
);

CREATE TABLE travelchamp_learning.loyalty_gifts (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    gift_type varchar(30) NOT NULL CHECK (
        gift_type IN ('Cadeau', 'Cadeau de luxe', 'Rabais')
    ),
    value_amount numeric(10,2) NOT NULL,
    required_points integer NOT NULL
);

CREATE TABLE travelchamp_learning.client_loyalty (
    client_id integer PRIMARY KEY REFERENCES travelchamp_learning.clients(id),
    loyalty_number integer GENERATED ALWAYS AS IDENTITY UNIQUE,
    point_balance integer NOT NULL DEFAULT 0,
    class_number integer,
    comments varchar(2000),
    start_date date NOT NULL DEFAULT CURRENT_DATE
);

CREATE TABLE travelchamp_learning.loyalty_transactions (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    loyalty_number integer NOT NULL REFERENCES travelchamp_learning.client_loyalty(loyalty_number),
    points_changed integer,
    balance_before integer,
    balance_after integer,
    gift_id integer REFERENCES travelchamp_learning.loyalty_gifts(id),
    gift_count integer
);

-- Legacy plaintext passwords are not copied into the PostgreSQL application.
-- password_legacy_note documents that this learning data came from TP3 only.
INSERT INTO travelchamp_learning.guides
    (id, name, phone, is_administrator)
VALUES
    (5,  'Fonseca',    '(917)212-5432', false),
    (10, 'Malenfant',  '(581)234-0827', false),
    (15, 'Delgado',    '(682)131-6723', true),
    (20, 'Melquiadez', '(412)441-6769', true);

INSERT INTO travelchamp_learning.clients
    (id, last_name, first_name, phone, email, password_legacy_note,
     address, city, postal_code)
VALUES
    (10000, 'Escalante', 'Alfredo', '(819)222-1111', 'escalalf@email.com',
     'Legacy TP3 password; migrate with Identity hashing', '45 Rue des Fleurs', 'Quebec', 'G2A 2A2'),
    (10001, 'Castillo', 'Carlos', '(581)555-2222', 'casticar@email.com',
     'Legacy TP3 password; migrate with Identity hashing', '100 Rue Ste-Catherine', 'Quebec', 'J1B 1B1'),
    (10002, 'Perez', 'Ramon', '(414)333-1111', 'rampe@email.com',
     'Legacy TP3 password; migrate with Identity hashing', '87 Rue des Coquitos', 'Quebec', 'G1K 3B2'),
    (10003, 'Donahue', 'Charlie', '(327)999-3421', 'doncha@email.com',
     'Legacy TP3 password; migrate with Identity hashing', '103 Rue Ste-Eulalie', 'Quebec', 'J1C 6Z4'),
    (10004, 'Matingly', 'Don', '(415)432-1111', 'mandon@email.com',
     'Legacy TP3 password; migrate with Identity hashing', '87 Rue des Coquitos', 'Quebec', 'G3K 3A3'),
    (10005, 'Canseco', 'Jose', '(327)967-8214', 'canjo@email.com',
     'Legacy TP3 password; migrate with Identity hashing', '103 Rue Ste-Eulalie', 'Quebec', 'R2C 1F5');

INSERT INTO travelchamp_learning.carriers
    (id, code, name, contact_name, phone, address, city, postal_code)
VALUES
    (1, 'EXPRE1234', 'ExpressVoyage', 'Omar Vizquel', '(418)123-1234',
     '10 Rue du Port', 'Quebec', 'G1A 1A1'),
    (2, 'MARAC5678', 'AventureBus', 'Miguel Cabrera', '(514)987-6543',
     '200 Boul. Rene-Levesque', 'Montreal', 'H2Z 1A3');

INSERT INTO travelchamp_learning.buses
    (serial_number, make, manufacture_year, seat_count, carrier_id)
VALUES
    ('00001', 'Mercedes', 2023, 50, 1),
    ('00002', 'Volvo',    2024, 55, 2),
    ('00003', 'Mercedes', 2023, 50, 1),
    ('00004', 'Volvo',    2024, 55, 2);

INSERT INTO travelchamp_learning.trips
    (id, trip_date, destination, guide_id, meal_time, return_time, bus_id,
     promotional_photo_path, notes)
VALUES
    (1,  DATE '2024-04-12', 'Chicago',        5,  TIME '11:15', TIME '23:30', 1, './photos/promo1.png',  'Cubs vs Cardinals'),
    (2,  DATE '2024-05-20', 'New York',       10,  TIME '12:00', TIME '23:00', 2, './photos/promo2.png',  'Yankees vs Blue Jays'),
    (3,  DATE '2024-06-05', 'Maine',          15,  TIME '12:00', TIME '21:00', 3, './photos/promo3.png',  'Boston Runners vs Voltiyeur Drummond'),
    (4,  DATE '2024-06-10', 'Ottawa',         20,  TIME '12:00', TIME '21:00', 4, './photos/promo4.png',  'Toronto Blue Jays vs Ottawa Captains'),
    (5,  DATE '2024-06-21', 'Toronto',        15,  TIME '13:00', TIME '22:00', 1, './photos/promo5.png',  'Toronto Blue Jays vs Whatevers from Anywhere'),
    (6,  DATE '2024-07-15', 'Toronto',         5,  TIME '13:00', TIME '22:00', 2, './photos/promo6.png',  'Toronto Blue Jays vs Boston Red Sox'),
    (7,  DATE '2024-08-03', 'Boston',          10, TIME '13:30', TIME '22:15', 3, './photos/promo7.png',  'Red Sox vs Mariners'),
    (8,  DATE '2024-09-17', 'Trois Rivieres',  15, TIME '13:30', TIME '22:15', 4, './photos/promo8.png',  'Quebec Raptors vs Captains TR'),
    (9,  DATE '2025-04-03', 'Drummondville',   20, TIME '14:30', TIME '23:15', 1, './photos/promo9.png',  'Lions vs Voltiyeurs'),
    (10, DATE '2025-05-26', 'New York',        10, TIME '14:00', TIME '20:15', 2, './photos/promo10.png', 'Yankees vs Expos');

INSERT INTO travelchamp_learning.departures
    (trip_id, departure_time, location)
VALUES
    (1,  TIME '05:45', 'Universite Laval'),
    (2,  TIME '06:00', 'Gare du Palais'),
    (3,  TIME '08:00', 'McDonalds Rue Paris'),
    (4,  TIME '07:30', 'Gare du Palais'),
    (5,  TIME '07:45', 'Gare du Trotoir'),
    (6,  TIME '08:00', 'Berri-UQAM'),
    (7,  TIME '07:15', 'Place d''Armes'),
    (8,  TIME '07:30', 'Universite Laval'),
    (9,  TIME '07:15', 'Gare du MontRoyal'),
    (10, TIME '06:00', 'Berri-UQAM');

INSERT INTO travelchamp_learning.reservations
    (client_id, departure_id, number_of_days, deposit_amount, total_cost, room_reference)
VALUES
    (10000, 1, 4, 120.00, 500.00, '103'),
    (10001, 2, 2,  90.00, 250.00, '104'),
    (10002, 3, 2, 110.00, 330.00, '109'),
    (10003, 4, 2, 100.00, 300.00, '101'),
    (10004, 5, 2,  90.00, 260.00, '105'),
    (10005, 6, 3, 150.00, 400.00, '102'),
    (10003, 7, 3, 160.00, 420.00, '107'),
    (10005, 8, 2, 100.00, 300.00, '110'),
    (10002, 9, 3, 160.00, 420.00, '106'),
    (10000, 10, 2, 100.00, 290.00, '108');

-- PostgreSQL learning queries:
-- SELECT t.destination, t.trip_date, d.departure_time, d.location
-- FROM travelchamp_learning.trips t
-- JOIN travelchamp_learning.departures d ON d.trip_id = t.id
-- ORDER BY t.trip_date;
