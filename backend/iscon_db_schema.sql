--
-- PostgreSQL database dump
--

\restrict fNFtXChGjkUDxqbbqKTMhpWHnAlNGzrIcIJGkdDFfwgftXlim4fGuOrYFYgWHre

-- Dumped from database version 17.6
-- Dumped by pg_dump version 18.0

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: announcements; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.announcements (
    id character varying(50) NOT NULL,
    package_id character varying(50),
    title character varying(255) NOT NULL,
    content text NOT NULL,
    "time" timestamp with time zone NOT NULL,
    priority character varying(10) NOT NULL,
    created_at timestamp with time zone DEFAULT now(),
    CONSTRAINT announcements_priority_check CHECK (((priority)::text = ANY (ARRAY['Normal'::text, 'Urgent'::text])))
);


ALTER TABLE public.announcements OWNER TO postgres;

--
-- Name: expenses; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.expenses (
    id character varying(50) NOT NULL,
    package_id character varying(50),
    department character varying(30) NOT NULL,
    description text NOT NULL,
    amount numeric(10,2) NOT NULL,
    date date NOT NULL,
    status character varying(20) NOT NULL,
    vendor character varying(255) NOT NULL,
    type character varying(50) DEFAULT 'expense'::character varying,
    donation_from character varying(255) DEFAULT ''::character varying,
    donated_to character varying(255) DEFAULT ''::character varying,
    through_whom character varying(50),
    volunteer_id character varying(50),
    payee_yatri_id character varying(50),
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now(),
    CONSTRAINT expenses_amount_check CHECK ((amount >= (0)::numeric)),
    CONSTRAINT expenses_department_check CHECK (((department)::text = ANY (ARRAY['Food'::text, 'Accommodation'::text, 'Transport'::text, 'Religious'::text, 'Medical'::text, 'Volunteer'::text, 'General'::text]))),
    CONSTRAINT expenses_status_check CHECK (((status)::text = ANY (ARRAY['Pending'::text, 'Approved'::text])))
);


ALTER TABLE public.expenses OWNER TO postgres;

--
-- Name: family_members; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.family_members (
    id integer NOT NULL,
    yatri_id character varying(50) NOT NULL,
    name character varying(255) NOT NULL,
    age integer NOT NULL,
    gender character varying(10) NOT NULL,
    relationship character varying(100) NOT NULL,
    amount_paid numeric(10,2) DEFAULT 0,
    CONSTRAINT family_members_age_check CHECK (((age > 0) AND (age < 120))),
    CONSTRAINT family_members_gender_check CHECK (((gender)::text = ANY (ARRAY['Male'::text, 'Female'::text, 'Other'::text])))
);


ALTER TABLE public.family_members OWNER TO postgres;

--
-- Name: family_members_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.family_members ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.family_members_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: hotels; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.hotels (
    id character varying(50) NOT NULL,
    name character varying(200) NOT NULL,
    manager_name character varying(200) DEFAULT ''::character varying,
    phone character varying(50) DEFAULT ''::character varying,
    address character varying(500) DEFAULT ''::character varying,
    email character varying(200) DEFAULT ''::character varying,
    city character varying(200) DEFAULT ''::character varying,
    rating character varying(50) DEFAULT 'Ashram'::character varying,
    gst_no character varying(100) DEFAULT ''::character varying,
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now()
);


ALTER TABLE public.hotels OWNER TO postgres;

--
-- Name: incomes; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.incomes (
    id character varying(50) NOT NULL,
    package_id character varying(50) DEFAULT 'pkg-1'::character varying,
    type character varying(50) NOT NULL,
    received_from character varying(255) NOT NULL,
    amount numeric(10,2) NOT NULL,
    date date NOT NULL,
    mode character varying(50) NOT NULL,
    description text DEFAULT ''::text,
    linked_yatri_id character varying(50),
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now()
);


ALTER TABLE public.incomes OWNER TO postgres;

--
-- Name: itinerary_schedule; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.itinerary_schedule (
    id integer NOT NULL,
    itinerary_id integer NOT NULL,
    time_slot character varying(20) NOT NULL,
    activity text NOT NULL,
    type character varying(20) NOT NULL,
    CONSTRAINT itinerary_schedule_type_check CHECK (((type)::text = ANY (ARRAY['Temple'::text, 'Darshan'::text, 'Lecture'::text, 'Bhajan'::text, 'Food'::text, 'Travel'::text, 'Rest'::text])))
);


ALTER TABLE public.itinerary_schedule OWNER TO postgres;

--
-- Name: itinerary_schedule_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.itinerary_schedule ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.itinerary_schedule_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: lost_and_found; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.lost_and_found (
    id character varying(50) NOT NULL,
    item_name character varying(255) NOT NULL,
    description text DEFAULT ''::text,
    category character varying(100) DEFAULT ''::character varying,
    yatri_id character varying(50),
    yatri_name character varying(255) DEFAULT ''::character varying,
    yatri_phone character varying(50) DEFAULT ''::character varying,
    status character varying(20) NOT NULL,
    reported_date date NOT NULL,
    location character varying(255) DEFAULT ''::character varying,
    claimed_by character varying(255) DEFAULT ''::character varying
);


ALTER TABLE public.lost_and_found OWNER TO postgres;

--
-- Name: medical_incidents; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.medical_incidents (
    id character varying(50) NOT NULL,
    package_id character varying(50),
    yatri_id character varying(50),
    yatri_name character varying(255) NOT NULL,
    symptoms text NOT NULL,
    treatment text NOT NULL,
    doctor_name character varying(255) NOT NULL,
    status character varying(30) NOT NULL,
    date date NOT NULL,
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now(),
    CONSTRAINT medical_incidents_status_check CHECK (((status)::text = ANY (ARRAY['Treated'::text, 'Admitted'::text, 'Under Observation'::text])))
);


ALTER TABLE public.medical_incidents OWNER TO postgres;

--
-- Name: package_destinations; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.package_destinations (
    id integer NOT NULL,
    package_id character varying(50) NOT NULL,
    destination character varying(255) NOT NULL,
    seq_order integer NOT NULL
);


ALTER TABLE public.package_destinations OWNER TO postgres;

--
-- Name: package_destinations_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.package_destinations ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.package_destinations_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: package_itinerary; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.package_itinerary (
    id integer NOT NULL,
    package_id character varying(50) NOT NULL,
    day integer NOT NULL,
    destination character varying(255) NOT NULL,
    CONSTRAINT package_itinerary_day_check CHECK ((day >= 1))
);


ALTER TABLE public.package_itinerary OWNER TO postgres;

--
-- Name: package_itinerary_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.package_itinerary ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.package_itinerary_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: packages; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.packages (
    id character varying(50) NOT NULL,
    name character varying(255) NOT NULL,
    start_date date NOT NULL,
    end_date date NOT NULL,
    cost_per_person numeric(10,2) NOT NULL,
    status character varying(20) NOT NULL,
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now(),
    CONSTRAINT packages_check CHECK ((end_date >= start_date)),
    CONSTRAINT packages_cost_per_person_check CHECK ((cost_per_person >= (0)::numeric)),
    CONSTRAINT packages_status_check CHECK (((status)::text = ANY (ARRAY['Upcoming'::text, 'Active'::text, 'Completed'::text])))
);


ALTER TABLE public.packages OWNER TO postgres;

--
-- Name: room_allocations; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.room_allocations (
    id character varying(50) NOT NULL,
    package_id character varying(50) NOT NULL,
    room_id character varying(50) NOT NULL,
    allocated_gender character varying(20) NOT NULL,
    created_at timestamp with time zone DEFAULT now(),
    CONSTRAINT room_allocations_allocated_gender_check CHECK (((allocated_gender)::text = ANY (ARRAY['Male'::text, 'Female'::text, 'Family'::text, 'Any'::text])))
);


ALTER TABLE public.room_allocations OWNER TO postgres;

--
-- Name: rooms; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.rooms (
    id character varying(50) NOT NULL,
    hotel_id character varying(50) NOT NULL,
    room_number character varying(20) NOT NULL,
    type character varying(20) NOT NULL,
    capacity integer NOT NULL,
    building_name character varying(100) DEFAULT 'Main Block'::character varying NOT NULL,
    floor character varying(50) DEFAULT 'Ground Floor'::character varying NOT NULL,
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now(),
    CONSTRAINT rooms_capacity_check CHECK ((capacity > 0)),
    CONSTRAINT rooms_type_check CHECK (((type)::text = ANY (ARRAY['Standard'::text, 'Deluxe'::text, 'Dormitory'::text])))
);


ALTER TABLE public.rooms OWNER TO postgres;

--
-- Name: vehicle_trips; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.vehicle_trips (
    id character varying(50) NOT NULL,
    package_id character varying(50) NOT NULL,
    vehicle_id character varying(50) NOT NULL,
    route text NOT NULL,
    current_location character varying(255),
    eta_minutes integer,
    transit_status character varying(20),
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now(),
    CONSTRAINT vehicle_trips_eta_minutes_check CHECK ((eta_minutes >= 0)),
    CONSTRAINT vehicle_trips_transit_status_check CHECK (((transit_status)::text = ANY (ARRAY['On Time'::text, 'Delayed'::text, 'Departed'::text, 'Arrived'::text])))
);


ALTER TABLE public.vehicle_trips OWNER TO postgres;

--
-- Name: vehicles; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.vehicles (
    id character varying(50) NOT NULL,
    type character varying(20) NOT NULL,
    name character varying(255) NOT NULL,
    number_plate character varying(50) NOT NULL,
    capacity integer NOT NULL,
    driver_name character varying(255) NOT NULL,
    driver_phone character varying(50) NOT NULL,
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now(),
    CONSTRAINT vehicles_capacity_check CHECK ((capacity > 0)),
    CONSTRAINT vehicles_type_check CHECK (((type)::text = ANY (ARRAY['Bus'::text, 'Train'::text, 'Flight'::text, 'Taxi'::text])))
);


ALTER TABLE public.vehicles OWNER TO postgres;

--
-- Name: volunteers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.volunteers (
    id character varying(50) NOT NULL,
    package_id character varying(50),
    name character varying(255) NOT NULL,
    phone character varying(20) NOT NULL,
    assigned_department character varying(30) NOT NULL,
    shift character varying(50) NOT NULL,
    duty_location character varying(255) NOT NULL,
    status character varying(20) NOT NULL,
    yatri_id character varying(50),
    advance_amount numeric(10,2) DEFAULT 0,
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now(),
    CONSTRAINT volunteers_assigned_department_check CHECK (((assigned_department)::text = ANY (ARRAY['Food'::text, 'Accommodation'::text, 'Transport'::text, 'Religious'::text, 'Medical'::text, 'General'::text]))),
    CONSTRAINT volunteers_shift_check CHECK (((shift)::text = ANY (ARRAY['Morning (6 AM - 2 PM)'::text, 'Evening (2 PM - 10 PM)'::text, 'Night (10 PM - 6 AM)'::text]))),
    CONSTRAINT volunteers_status_check CHECK (((status)::text = ANY (ARRAY['On Duty'::text, 'Off Duty'::text])))
);


ALTER TABLE public.volunteers OWNER TO postgres;

--
-- Name: vw_package_destinations_summary; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.vw_package_destinations_summary AS
 SELECT package_id,
    array_agg(destination ORDER BY seq_order) AS destinations
   FROM public.package_destinations
  GROUP BY package_id;


ALTER VIEW public.vw_package_destinations_summary OWNER TO postgres;

--
-- Name: yatri_attendance; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.yatri_attendance (
    yatri_id character varying(50) NOT NULL,
    checkpoint_id character varying(100) NOT NULL,
    is_present boolean DEFAULT true NOT NULL,
    marked_at timestamp with time zone DEFAULT now()
);


ALTER TABLE public.yatri_attendance OWNER TO postgres;

--
-- Name: yatri_beds; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.yatri_beds (
    yatri_id character varying(50) NOT NULL,
    room_allocation_id character varying(50) NOT NULL,
    bed_index integer NOT NULL
);


ALTER TABLE public.yatri_beds OWNER TO postgres;

--
-- Name: yatri_groups; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.yatri_groups (
    id character varying(50) NOT NULL,
    package_id character varying(50) NOT NULL,
    group_name character varying(200) NOT NULL,
    group_color character varying(50) DEFAULT ''::character varying,
    leader_yatri_id character varying(50),
    created_at timestamp with time zone DEFAULT now()
);


ALTER TABLE public.yatri_groups OWNER TO postgres;

--
-- Name: yatri_payments; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.yatri_payments (
    id integer NOT NULL,
    yatri_id character varying(50) NOT NULL,
    amount numeric(10,2) NOT NULL,
    date date NOT NULL,
    "time" character varying(20) NOT NULL,
    method character varying(50) NOT NULL,
    remarks text DEFAULT ''::text
);


ALTER TABLE public.yatri_payments OWNER TO postgres;

--
-- Name: yatri_seats; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.yatri_seats (
    yatri_id character varying(50) NOT NULL,
    vehicle_trip_id character varying(50) NOT NULL,
    seat_number integer NOT NULL
);


ALTER TABLE public.yatri_seats OWNER TO postgres;

--
-- Name: yatris; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.yatris (
    id character varying(50) NOT NULL,
    package_id character varying(50),
    name character varying(255) NOT NULL,
    age integer NOT NULL,
    gender character varying(10) NOT NULL,
    phone character varying(20) NOT NULL,
    booking_type character varying(20) NOT NULL,
    id_type character varying(50) NOT NULL,
    id_number character varying(50) NOT NULL,
    address character varying(500) DEFAULT ''::character varying,
    emergency_contact jsonb DEFAULT '{}'::jsonb NOT NULL,
    payment_status character varying(20) NOT NULL,
    amount_paid numeric(10,2) DEFAULT 0 NOT NULL,
    total_amount numeric(10,2) DEFAULT 0 NOT NULL,
    bus_allocated character varying(50),
    room_allocated character varying(50),
    checked_in boolean DEFAULT false NOT NULL,
    checked_out boolean DEFAULT false NOT NULL,
    relationship character varying(200) DEFAULT ''::character varying,
    room_cost_mode character varying(50) DEFAULT 'Included'::character varying,
    room_charges numeric(10,2) DEFAULT 0,
    group_id character varying(50),
    is_group_leader boolean DEFAULT false,
    initiated_name character varying(255) DEFAULT ''::character varying,
    medical_conditions text[] DEFAULT '{}'::text[],
    blood_group character varying(20) DEFAULT ''::character varying,
    risk_level character varying(20) DEFAULT 'Low'::character varying,
    created_at timestamp with time zone DEFAULT now(),
    updated_at timestamp with time zone DEFAULT now(),
    CONSTRAINT yatris_age_check CHECK (((age > 0) AND (age < 120))),
    CONSTRAINT yatris_amount_paid_check CHECK ((amount_paid >= (0)::numeric)),
    CONSTRAINT yatris_booking_type_check CHECK (((booking_type)::text = ANY (ARRAY['Individual'::text, 'Family'::text, 'Group'::text]))),
    CONSTRAINT yatris_gender_check CHECK (((gender)::text = ANY (ARRAY['Male'::text, 'Female'::text, 'Other'::text]))),
    CONSTRAINT yatris_payment_status_check CHECK (((payment_status)::text = ANY (ARRAY['Pending'::text, 'Partial'::text, 'Paid'::text]))),
    CONSTRAINT yatris_total_amount_check CHECK ((total_amount >= (0)::numeric))
);


ALTER TABLE public.yatris OWNER TO postgres;

--
-- Name: vw_yatri_full; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.vw_yatri_full AS
 SELECT y.id,
    y.package_id,
    y.name,
    y.age,
    y.gender,
    y.phone,
    y.booking_type,
    y.id_type,
    y.id_number,
    y.address,
    y.emergency_contact,
    y.payment_status,
    y.amount_paid,
    y.total_amount,
    y.bus_allocated,
    y.room_allocated,
    y.checked_in,
    y.checked_out,
    y.relationship,
    y.room_cost_mode,
    y.room_charges,
    y.group_id,
    y.is_group_leader,
    y.initiated_name,
    y.medical_conditions,
    y.blood_group,
    y.risk_level,
    y.created_at,
    y.updated_at,
    g.group_name,
    g.group_color,
    COALESCE(seats.seat_numbers, '{}'::integer[]) AS seat_allocated,
    COALESCE(beds.bed_indexes, '{}'::integer[]) AS bed_allocated,
    COALESCE(att.attendance_map, '{}'::jsonb) AS attendance,
    COALESCE(pay.payment_history, '[]'::jsonb) AS payment_history
   FROM (((((public.yatris y
     LEFT JOIN public.yatri_groups g ON (((g.id)::text = (y.group_id)::text)))
     LEFT JOIN ( SELECT yatri_seats.yatri_id,
            array_agg(yatri_seats.seat_number) AS seat_numbers
           FROM public.yatri_seats
          GROUP BY yatri_seats.yatri_id) seats ON (((seats.yatri_id)::text = (y.id)::text)))
     LEFT JOIN ( SELECT yatri_beds.yatri_id,
            array_agg(yatri_beds.bed_index) AS bed_indexes
           FROM public.yatri_beds
          GROUP BY yatri_beds.yatri_id) beds ON (((beds.yatri_id)::text = (y.id)::text)))
     LEFT JOIN ( SELECT yatri_attendance.yatri_id,
            jsonb_object_agg(yatri_attendance.checkpoint_id, yatri_attendance.is_present) AS attendance_map
           FROM public.yatri_attendance
          GROUP BY yatri_attendance.yatri_id) att ON (((att.yatri_id)::text = (y.id)::text)))
     LEFT JOIN ( SELECT yatri_payments.yatri_id,
            jsonb_agg(jsonb_build_object('amount', yatri_payments.amount, 'date', yatri_payments.date, 'time', yatri_payments."time", 'method', yatri_payments.method, 'remarks', yatri_payments.remarks) ORDER BY yatri_payments.date) AS payment_history
           FROM public.yatri_payments
          GROUP BY yatri_payments.yatri_id) pay ON (((pay.yatri_id)::text = (y.id)::text)));


ALTER VIEW public.vw_yatri_full OWNER TO postgres;

--
-- Name: yatri_payments_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.yatri_payments ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.yatri_payments_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: announcements announcements_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.announcements
    ADD CONSTRAINT announcements_pkey PRIMARY KEY (id);


--
-- Name: expenses expenses_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.expenses
    ADD CONSTRAINT expenses_pkey PRIMARY KEY (id);


--
-- Name: family_members family_members_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.family_members
    ADD CONSTRAINT family_members_pkey PRIMARY KEY (id);


--
-- Name: hotels hotels_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.hotels
    ADD CONSTRAINT hotels_pkey PRIMARY KEY (id);


--
-- Name: incomes incomes_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.incomes
    ADD CONSTRAINT incomes_pkey PRIMARY KEY (id);


--
-- Name: itinerary_schedule itinerary_schedule_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.itinerary_schedule
    ADD CONSTRAINT itinerary_schedule_pkey PRIMARY KEY (id);


--
-- Name: lost_and_found lost_and_found_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.lost_and_found
    ADD CONSTRAINT lost_and_found_pkey PRIMARY KEY (id);


--
-- Name: medical_incidents medical_incidents_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.medical_incidents
    ADD CONSTRAINT medical_incidents_pkey PRIMARY KEY (id);


--
-- Name: package_destinations package_destinations_package_id_destination_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.package_destinations
    ADD CONSTRAINT package_destinations_package_id_destination_key UNIQUE (package_id, destination);


--
-- Name: package_destinations package_destinations_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.package_destinations
    ADD CONSTRAINT package_destinations_pkey PRIMARY KEY (id);


--
-- Name: package_itinerary package_itinerary_package_id_day_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.package_itinerary
    ADD CONSTRAINT package_itinerary_package_id_day_key UNIQUE (package_id, day);


--
-- Name: package_itinerary package_itinerary_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.package_itinerary
    ADD CONSTRAINT package_itinerary_pkey PRIMARY KEY (id);


--
-- Name: packages packages_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.packages
    ADD CONSTRAINT packages_pkey PRIMARY KEY (id);


--
-- Name: room_allocations room_allocations_package_id_room_id_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.room_allocations
    ADD CONSTRAINT room_allocations_package_id_room_id_key UNIQUE (package_id, room_id);


--
-- Name: room_allocations room_allocations_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.room_allocations
    ADD CONSTRAINT room_allocations_pkey PRIMARY KEY (id);


--
-- Name: rooms rooms_hotel_id_room_number_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rooms
    ADD CONSTRAINT rooms_hotel_id_room_number_key UNIQUE (hotel_id, room_number);


--
-- Name: rooms rooms_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rooms
    ADD CONSTRAINT rooms_pkey PRIMARY KEY (id);


--
-- Name: vehicle_trips vehicle_trips_package_id_vehicle_id_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.vehicle_trips
    ADD CONSTRAINT vehicle_trips_package_id_vehicle_id_key UNIQUE (package_id, vehicle_id);


--
-- Name: vehicle_trips vehicle_trips_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.vehicle_trips
    ADD CONSTRAINT vehicle_trips_pkey PRIMARY KEY (id);


--
-- Name: vehicles vehicles_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.vehicles
    ADD CONSTRAINT vehicles_pkey PRIMARY KEY (id);


--
-- Name: volunteers volunteers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.volunteers
    ADD CONSTRAINT volunteers_pkey PRIMARY KEY (id);


--
-- Name: yatri_attendance yatri_attendance_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_attendance
    ADD CONSTRAINT yatri_attendance_pkey PRIMARY KEY (yatri_id, checkpoint_id);


--
-- Name: yatri_beds yatri_beds_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_beds
    ADD CONSTRAINT yatri_beds_pkey PRIMARY KEY (room_allocation_id, bed_index);


--
-- Name: yatri_groups yatri_groups_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_groups
    ADD CONSTRAINT yatri_groups_pkey PRIMARY KEY (id);


--
-- Name: yatri_payments yatri_payments_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_payments
    ADD CONSTRAINT yatri_payments_pkey PRIMARY KEY (id);


--
-- Name: yatri_seats yatri_seats_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_seats
    ADD CONSTRAINT yatri_seats_pkey PRIMARY KEY (vehicle_trip_id, seat_number);


--
-- Name: yatris yatris_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatris
    ADD CONSTRAINT yatris_pkey PRIMARY KEY (id);


--
-- Name: idx_announcements_priority; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_announcements_priority ON public.announcements USING btree (priority);


--
-- Name: idx_expenses_department; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_expenses_department ON public.expenses USING btree (department);


--
-- Name: idx_expenses_package; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_expenses_package ON public.expenses USING btree (package_id);


--
-- Name: idx_family_members_yatri; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_family_members_yatri ON public.family_members USING btree (yatri_id);


--
-- Name: idx_itinerary_package; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_itinerary_package ON public.package_itinerary USING btree (package_id);


--
-- Name: idx_medical_date; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_medical_date ON public.medical_incidents USING btree (date);


--
-- Name: idx_medical_yatri; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_medical_yatri ON public.medical_incidents USING btree (yatri_id);


--
-- Name: idx_room_alloc_package; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_room_alloc_package ON public.room_allocations USING btree (package_id);


--
-- Name: idx_schedule_itinerary; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_schedule_itinerary ON public.itinerary_schedule USING btree (itinerary_id);


--
-- Name: idx_vehicle_trips_package; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_vehicle_trips_package ON public.vehicle_trips USING btree (package_id);


--
-- Name: idx_volunteers_dept; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_volunteers_dept ON public.volunteers USING btree (assigned_department);


--
-- Name: idx_volunteers_status; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_volunteers_status ON public.volunteers USING btree (status);


--
-- Name: idx_yatri_beds_yatri; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_yatri_beds_yatri ON public.yatri_beds USING btree (yatri_id);


--
-- Name: idx_yatri_payments_yatri; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_yatri_payments_yatri ON public.yatri_payments USING btree (yatri_id);


--
-- Name: idx_yatri_seats_yatri; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_yatri_seats_yatri ON public.yatri_seats USING btree (yatri_id);


--
-- Name: idx_yatris_checked_in; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_yatris_checked_in ON public.yatris USING btree (checked_in);


--
-- Name: idx_yatris_package_id; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_yatris_package_id ON public.yatris USING btree (package_id);


--
-- Name: idx_yatris_payment_status; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_yatris_payment_status ON public.yatris USING btree (payment_status);


--
-- Name: announcements announcements_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.announcements
    ADD CONSTRAINT announcements_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE SET NULL;


--
-- Name: expenses expenses_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.expenses
    ADD CONSTRAINT expenses_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE SET NULL;


--
-- Name: expenses expenses_payee_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.expenses
    ADD CONSTRAINT expenses_payee_yatri_id_fkey FOREIGN KEY (payee_yatri_id) REFERENCES public.yatris(id) ON DELETE SET NULL;


--
-- Name: expenses expenses_through_whom_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.expenses
    ADD CONSTRAINT expenses_through_whom_fkey FOREIGN KEY (through_whom) REFERENCES public.yatris(id) ON DELETE SET NULL;


--
-- Name: expenses expenses_volunteer_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.expenses
    ADD CONSTRAINT expenses_volunteer_id_fkey FOREIGN KEY (volunteer_id) REFERENCES public.volunteers(id) ON DELETE SET NULL;


--
-- Name: family_members family_members_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.family_members
    ADD CONSTRAINT family_members_yatri_id_fkey FOREIGN KEY (yatri_id) REFERENCES public.yatris(id) ON DELETE CASCADE;


--
-- Name: incomes incomes_linked_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.incomes
    ADD CONSTRAINT incomes_linked_yatri_id_fkey FOREIGN KEY (linked_yatri_id) REFERENCES public.yatris(id) ON DELETE SET NULL;


--
-- Name: incomes incomes_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.incomes
    ADD CONSTRAINT incomes_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE SET NULL;


--
-- Name: itinerary_schedule itinerary_schedule_itinerary_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.itinerary_schedule
    ADD CONSTRAINT itinerary_schedule_itinerary_id_fkey FOREIGN KEY (itinerary_id) REFERENCES public.package_itinerary(id) ON DELETE CASCADE;


--
-- Name: lost_and_found lost_and_found_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.lost_and_found
    ADD CONSTRAINT lost_and_found_yatri_id_fkey FOREIGN KEY (yatri_id) REFERENCES public.yatris(id) ON DELETE SET NULL;


--
-- Name: medical_incidents medical_incidents_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.medical_incidents
    ADD CONSTRAINT medical_incidents_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE SET NULL;


--
-- Name: medical_incidents medical_incidents_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.medical_incidents
    ADD CONSTRAINT medical_incidents_yatri_id_fkey FOREIGN KEY (yatri_id) REFERENCES public.yatris(id) ON DELETE SET NULL;


--
-- Name: package_destinations package_destinations_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.package_destinations
    ADD CONSTRAINT package_destinations_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE CASCADE;


--
-- Name: package_itinerary package_itinerary_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.package_itinerary
    ADD CONSTRAINT package_itinerary_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE CASCADE;


--
-- Name: room_allocations room_allocations_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.room_allocations
    ADD CONSTRAINT room_allocations_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE CASCADE;


--
-- Name: room_allocations room_allocations_room_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.room_allocations
    ADD CONSTRAINT room_allocations_room_id_fkey FOREIGN KEY (room_id) REFERENCES public.rooms(id) ON DELETE CASCADE;


--
-- Name: rooms rooms_hotel_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rooms
    ADD CONSTRAINT rooms_hotel_id_fkey FOREIGN KEY (hotel_id) REFERENCES public.hotels(id) ON DELETE CASCADE;


--
-- Name: vehicle_trips vehicle_trips_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.vehicle_trips
    ADD CONSTRAINT vehicle_trips_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE CASCADE;


--
-- Name: vehicle_trips vehicle_trips_vehicle_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.vehicle_trips
    ADD CONSTRAINT vehicle_trips_vehicle_id_fkey FOREIGN KEY (vehicle_id) REFERENCES public.vehicles(id) ON DELETE CASCADE;


--
-- Name: volunteers volunteers_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.volunteers
    ADD CONSTRAINT volunteers_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE SET NULL;


--
-- Name: volunteers volunteers_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.volunteers
    ADD CONSTRAINT volunteers_yatri_id_fkey FOREIGN KEY (yatri_id) REFERENCES public.yatris(id) ON DELETE SET NULL;


--
-- Name: yatri_attendance yatri_attendance_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_attendance
    ADD CONSTRAINT yatri_attendance_yatri_id_fkey FOREIGN KEY (yatri_id) REFERENCES public.yatris(id) ON DELETE CASCADE;


--
-- Name: yatri_beds yatri_beds_room_allocation_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_beds
    ADD CONSTRAINT yatri_beds_room_allocation_id_fkey FOREIGN KEY (room_allocation_id) REFERENCES public.room_allocations(id) ON DELETE CASCADE;


--
-- Name: yatri_beds yatri_beds_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_beds
    ADD CONSTRAINT yatri_beds_yatri_id_fkey FOREIGN KEY (yatri_id) REFERENCES public.yatris(id) ON DELETE CASCADE;


--
-- Name: yatri_groups yatri_groups_leader_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_groups
    ADD CONSTRAINT yatri_groups_leader_fkey FOREIGN KEY (leader_yatri_id) REFERENCES public.yatris(id) ON DELETE SET NULL;


--
-- Name: yatri_groups yatri_groups_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_groups
    ADD CONSTRAINT yatri_groups_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE CASCADE;


--
-- Name: yatri_payments yatri_payments_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_payments
    ADD CONSTRAINT yatri_payments_yatri_id_fkey FOREIGN KEY (yatri_id) REFERENCES public.yatris(id) ON DELETE CASCADE;


--
-- Name: yatri_seats yatri_seats_vehicle_trip_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_seats
    ADD CONSTRAINT yatri_seats_vehicle_trip_id_fkey FOREIGN KEY (vehicle_trip_id) REFERENCES public.vehicle_trips(id) ON DELETE CASCADE;


--
-- Name: yatri_seats yatri_seats_yatri_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatri_seats
    ADD CONSTRAINT yatri_seats_yatri_id_fkey FOREIGN KEY (yatri_id) REFERENCES public.yatris(id) ON DELETE CASCADE;


--
-- Name: yatris yatris_bus_allocated_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatris
    ADD CONSTRAINT yatris_bus_allocated_fkey FOREIGN KEY (bus_allocated) REFERENCES public.vehicle_trips(id) ON DELETE SET NULL;


--
-- Name: yatris yatris_group_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatris
    ADD CONSTRAINT yatris_group_id_fkey FOREIGN KEY (group_id) REFERENCES public.yatri_groups(id) ON DELETE SET NULL;


--
-- Name: yatris yatris_package_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatris
    ADD CONSTRAINT yatris_package_id_fkey FOREIGN KEY (package_id) REFERENCES public.packages(id) ON DELETE CASCADE;


--
-- Name: yatris yatris_room_allocated_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.yatris
    ADD CONSTRAINT yatris_room_allocated_fkey FOREIGN KEY (room_allocated) REFERENCES public.room_allocations(id) ON DELETE SET NULL;


--
-- PostgreSQL database dump complete
--

\unrestrict fNFtXChGjkUDxqbbqKTMhpWHnAlNGzrIcIJGkdDFfwgftXlim4fGuOrYFYgWHre

