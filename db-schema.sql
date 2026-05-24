--
-- PostgreSQL database dump
--

\restrict sEYdxLvUuHqIMH4E69W4kQVK1BLahIWjKNwv8ujX785RZeljjMuzOJ6raXdRvwA

-- Dumped from database version 14.22
-- Dumped by pg_dump version 14.22

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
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
-- Name: map; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.map (
    id integer NOT NULL,
    "Name" character varying(50) NOT NULL,
    description character varying(800),
    rows integer NOT NULL,
    columns integer NOT NULL,
    issquare boolean GENERATED ALWAYS AS (((rows > 0) AND (rows = columns))) STORED,
    createddate timestamp without time zone NOT NULL,
    modifieddate timestamp without time zone NOT NULL
);


ALTER TABLE public.map OWNER TO postgres;

--
-- Name: map_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.map ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.map_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: robotcommand; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.robotcommand (
    id integer NOT NULL,
    "Name" character varying(50) NOT NULL,
    description character varying(800),
    ismovecommand boolean NOT NULL,
    createddate timestamp without time zone NOT NULL,
    modifieddate timestamp without time zone NOT NULL
);


ALTER TABLE public.robotcommand OWNER TO postgres;

--
-- Name: robotcommand_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.robotcommand ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.robotcommand_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: user; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."user" (
    id integer NOT NULL,
    email character varying(150) NOT NULL,
    firstname character varying(50) NOT NULL,
    lastname character varying(50) NOT NULL,
    passwordhash character varying(500) NOT NULL,
    description character varying(800),
    role character varying(20),
    createddate timestamp without time zone NOT NULL,
    modifieddate timestamp without time zone NOT NULL,
    CONSTRAINT user_role_check CHECK (((role)::text = ANY ((ARRAY['Admin'::character varying, 'User'::character varying])::text[])))
);


ALTER TABLE public."user" OWNER TO postgres;

--
-- Name: user_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."user" ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.user_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Data for Name: map; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.map (id, "Name", description, rows, columns, createddate, modifieddate) FROM stdin;
2	Wide Map	Wide 5x10 grid	5	10	2022-07-30 00:00:00	2022-07-30 00:00:00
4	string	string	0	0	2026-05-24 16:05:49.080099	2026-05-24 16:05:49.080194
\.


--
-- Data for Name: robotcommand; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.robotcommand (id, "Name", description, ismovecommand, createddate, modifieddate) FROM stdin;
1	LEFT	\N	t	2022-07-30 00:00:00	2022-07-30 00:00:00
2	RIGHT	\N	t	2022-07-30 00:00:00	2022-07-30 00:00:00
3	MOVE	\N	t	2022-07-30 00:00:00	2022-07-30 00:00:00
4	PLACE	\N	t	2022-07-30 00:00:00	2022-07-30 00:00:00
5	REPORT	Report current state	f	2022-07-30 00:00:00	2022-07-30 00:00:00
6	ATTACK	Attack command	f	2022-07-30 00:00:00	2022-07-30 00:00:00
7	SPIN	Blink the robot	f	2026-05-07 12:00:48.239513	2026-05-07 12:00:48.246252
8	explode	Blink the robot	f	2026-05-07 12:01:42.389807	2026-05-07 12:01:42.396658
9	implode	Blink the robot	f	2026-05-08 20:20:58.472379	2026-05-08 20:20:58.477986
10	dance	Blink the robot	f	2026-05-17 19:13:16.784496	2026-05-17 19:13:16.78471
11	dont dance	Blink the robot	f	2026-05-17 19:50:41.062043	2026-05-17 19:50:41.062415
13	string	string	t	2026-05-24 16:10:41.703867	2026-05-24 16:10:41.70388
14	sing	string	t	2026-05-24 16:17:52.507431	2026-05-24 16:17:52.507446
15	laugh	string	t	2026-05-24 16:58:57.910086	2026-05-24 16:58:57.910096
\.


--
-- Data for Name: user; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."user" (id, email, firstname, lastname, passwordhash, description, role, createddate, modifieddate) FROM stdin;
3	admin@test.com	Akshit	Bhullar	$2a$12$Ca/7IGxlPEGMdMTwl6vblO2PdX6paQcRwalSROUntXo2v1hwN6WuK	Main admin account	Admin	2026-05-09 20:26:13.135045	2026-05-09 20:26:13.13506
4	user@test.com	Test	User	$2a$12$qEKzdYVprwizJXQOmUVynuzHcxCbMrHl4D91lutO1UPVyHx1e.9jS	Regular user account	User	2026-05-09 20:36:39.682387	2026-05-09 20:36:39.6824
5	test@example.com	Akshit	Bhullar	$2a$12$iSWwJ7cJr.PTR/UMRSIXx.FHQ7QjndZR3A2PIwrEQXGsJ0yBpBxie	test user	User	2026-05-24 15:58:05.821052	2026-05-24 15:58:05.821496
6	admin2@test.com	Akshit	Bhullar	$2a$12$L.uf2On0F/lPrNwu2HcIq.sVrWcjTSztW8lYmwyhcOaSW69hjIknO	Admin user	Admin	2026-05-24 16:15:18.630417	2026-05-24 16:15:18.630765
7	pbkduser@test.com	Test	PBKDF2	AQAAAAIAAYagAAAAENoZ6XxMJZ6MhQOhKXgvED/+z5/FTvfXQormgnhG46HNmmliXcBZgUcduSKoSaOsEA==	PBKDF2 test user	Admin	2026-05-24 16:21:26.355898	2026-05-24 16:21:26.356114
8	newuser@test.com	harry	kane	$2a$12$kyBn/A1ZHZ/e987a688lAeRdJy1m7m0z2VbaZxd6ie1w.HUhITOYK	New test user	User	2026-05-24 16:46:12.959472	2026-05-24 16:46:12.959798
9	newadmin@test.com	jude	Bell	AQAAAAIAAYagAAAAEOiSOLQbWL0HbsyNVZupoclW3PsnAo2g/cqWCTBOf9o4XSWyr/4GX1g/oR3An9wfow==	New admin user	Admin	2026-05-24 17:01:39.410101	2026-05-24 17:01:39.410203
\.


--
-- Name: map_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.map_id_seq', 4, true);


--
-- Name: robotcommand_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.robotcommand_id_seq', 15, true);


--
-- Name: user_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.user_id_seq', 9, true);


--
-- Name: map pk_map; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.map
    ADD CONSTRAINT pk_map PRIMARY KEY (id);


--
-- Name: robotcommand pk_robotcommand; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.robotcommand
    ADD CONSTRAINT pk_robotcommand PRIMARY KEY (id);


--
-- Name: user user_email_unique; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."user"
    ADD CONSTRAINT user_email_unique UNIQUE (email);


--
-- Name: user user_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."user"
    ADD CONSTRAINT user_pkey PRIMARY KEY (id);


--
-- PostgreSQL database dump complete
--

\unrestrict sEYdxLvUuHqIMH4E69W4kQVK1BLahIWjKNwv8ujX785RZeljjMuzOJ6raXdRvwA

