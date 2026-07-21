-- ============================================================
-- TRUNCATE ALL TABLES TO AVOID CONFLICTS AND RESTART IDENTITIES
-- ============================================================
TRUNCATE TABLE public.packages             RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.package_destinations RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.package_itinerary    RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.itinerary_schedule   RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.yatri_groups         RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.yatris               RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.family_members       RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.yatri_payments       RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.yatri_attendance     RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.vehicles             RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.vehicle_trips        RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.yatri_seats          RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.hotels               RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.rooms                RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.room_allocations     RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.yatri_beds           RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.volunteers           RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.expenses             RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.incomes              RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.announcements      RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.medical_incidents    RESTART IDENTITY CASCADE;
TRUNCATE TABLE public.lost_and_found       RESTART IDENTITY CASCADE;

-- ============================================================
-- 1. packages
-- ============================================================
INSERT INTO public.packages (id, name, start_date, end_date, cost_per_person, status) VALUES
  ('pkg-1', 'Chardham Yatra Devotional Tour', '2026-07-10', '2026-07-22', 35000.00, 'Active'),
  ('pkg-2', 'Ayodhya Dham & Kashi Vishwanath Tour', '2026-08-05', '2026-08-11', 18500.00, 'Upcoming'),
  ('pkg-3', 'Jagannath Puri Rath Yatra Tour', '2026-09-01', '2026-09-07', 22000.00, 'Upcoming');

-- ============================================================
-- 2. package_destinations
-- ============================================================
INSERT INTO public.package_destinations (package_id, destination, seq_order) VALUES
  ('pkg-1', 'Yamunotri', 1),
  ('pkg-1', 'Gangotri', 2),
  ('pkg-1', 'Kedarnath', 3),
  ('pkg-2', 'Varanasi', 1),
  ('pkg-2', 'Prayagraj', 2),
  ('pkg-2', 'Ayodhya', 3),
  ('pkg-3', 'Bhubaneswar', 1),
  ('pkg-3', 'Puri', 2),
  ('pkg-3', 'Konark', 3);

-- ============================================================
-- 3. package_itinerary
-- ============================================================
INSERT INTO public.package_itinerary (package_id, day, destination) VALUES
  ('pkg-1', 1, 'Haridwar to Barkot'),
  ('pkg-1', 2, 'Barkot to Yamunotri & back'),
  ('pkg-1', 3, 'Barkot to Uttarkashi'),
  ('pkg-2', 1, 'Arrival at Varanasi'),
  ('pkg-2', 2, 'Kashi Vishwanath Darshan'),
  ('pkg-2', 3, 'Varanasi to Prayagraj'),
  ('pkg-3', 1, 'Arrival at Bhubaneswar'),
  ('pkg-3', 2, 'Bhubaneswar to Puri'),
  ('pkg-3', 3, 'Puri Jagannath Temple Darshan');

-- ============================================================
-- 4. itinerary_schedule
-- ============================================================
INSERT INTO public.itinerary_schedule (itinerary_id, time_slot, activity, type) VALUES
  (1, '06:00 AM', 'Boarding Bus at Haridwar Railway Station', 'Travel'),
  (1, '09:00 AM', 'Breakfast & Tea at Dehradun Highway', 'Food'),
  (1, '08:00 PM', 'Dinner and Rest at Barkot', 'Rest'),
  (2, '05:00 AM', 'Departure to Janki Chatti', 'Travel'),
  (2, '11:30 AM', 'Holy Dip, Yamuna Darshan & Pooja', 'Darshan'),
  (2, '08:00 PM', 'Dinner & Rest', 'Rest'),
  (3, '07:30 AM', 'Travel to Uttarkashi along Yamuna Valley', 'Travel'),
  (3, '04:30 PM', 'Visit Kashi Vishwanath Temple Uttarkashi', 'Temple'),
  (3, '08:30 PM', 'Dinner', 'Food');

-- ============================================================
-- 5. yatri_groups
-- ============================================================
INSERT INTO public.yatri_groups (id, package_id, group_name, group_color, leader_yatri_id) VALUES
  ('grp-1', 'pkg-1', 'Ganga Group', 'Blue', NULL),
  ('grp-2', 'pkg-2', 'Yamuna Group', 'Yellow', NULL),
  ('grp-3', 'pkg-3', 'Saraswati Group', 'Green', NULL);

-- ============================================================
-- 6. hotels
-- ============================================================
INSERT INTO public.hotels (id, name, manager_name, phone, address, email, city, rating, gst_no) VALUES
  ('htl-1', 'Barkot Kedarnath Ashram', 'Swami Premkrishnanand', '9876543211', 'Barkot Road', 'info@ashram.org', 'Barkot', 'Ashram', 'GST1001'),
  ('htl-2', 'Uttarkashi Badri Bhavan', 'Shri Ram Prasad', '9412039922', 'Main Market', 'contact@badribhavan.in', 'Uttarkashi', 'Standard', 'GST1002'),
  ('htl-3', 'Varanasi Grand Ashram', 'Mahant Adityanath', '9011223345', 'Assi Ghat', 'varanasiashram@gmail.com', 'Varanasi', 'Deluxe', 'GST1003');

-- ============================================================
-- 7. rooms
-- ============================================================
INSERT INTO public.rooms (id, hotel_id, room_number, type, capacity, building_name, floor) VALUES
  ('rm-101', 'htl-1', '101', 'Deluxe', 4, 'Ganga Block', '1st Floor'),
  ('rm-102', 'htl-1', '102', 'Standard', 3, 'Ganga Block', 'Ground Floor'),
  ('rm-201', 'htl-2', '201', 'Deluxe', 2, 'Badri Dham Block', 'Top Floor');

-- ============================================================
-- 8. room_allocations
-- ============================================================
INSERT INTO public.room_allocations (id, package_id, room_id, allocated_gender) VALUES
  ('alloc-1', 'pkg-1', 'rm-101', 'Family'),
  ('alloc-2', 'pkg-1', 'rm-102', 'Female'),
  ('alloc-3', 'pkg-2', 'rm-201', 'Any');

-- ============================================================
-- 9. vehicles
-- ============================================================
INSERT INTO public.vehicles (id, type, name, number_plate, capacity, driver_name, driver_phone) VALUES
  ('bus-1', 'Bus', 'Saffron Express 01 Volvo', 'UK 07 TA 4922', 30, 'Manpreet Singh', '9876543210'),
  ('bus-2', 'Bus', 'Saffron Express 02 Coach', 'UK 07 TA 8899', 30, 'Sanjay Dutt Negi', '9412039911'),
  ('train-1', 'Train', 'Vande Bharat Express A1', 'Train 22415', 48, 'IRCTC Pilot', '139');

-- ============================================================
-- 10. vehicle_trips
-- ============================================================
INSERT INTO public.vehicle_trips (id, package_id, vehicle_id, route, current_location, eta_minutes, transit_status) VALUES
  ('trip-1', 'pkg-1', 'bus-1', 'Haridwar - Barkot', 'Dehradun Highway', 45, 'On Time'),
  ('trip-2', 'pkg-1', 'bus-2', 'Haridwar - Barkot', 'Haridwar Station', 10, 'On Time'),
  ('trip-3', 'pkg-2', 'train-1', 'New Delhi - Varanasi', 'Kanpur Central', 120, 'Delayed');

-- ============================================================
-- 11. yatris
-- ============================================================
INSERT INTO public.yatris (id, package_id, name, age, gender, phone, booking_type, id_type, id_number, address, emergency_contact, payment_status, amount_paid, total_amount, bus_allocated, room_allocated, checked_in, checked_out, relationship, room_cost_mode, room_charges, group_id, is_group_leader, initiated_name, medical_conditions, blood_group, risk_level) VALUES
  ('y-101', 'pkg-1', 'Ramchandra Joshi', 62, 'Male', '9822304122', 'Family', 'Aadhaar Card', '4822-1922-3044', 'Pune', '{"name":"Milind Joshi","phone":"9844012299","relation":"Brother"}', 'Paid', 105000.00, 105000.00, 'trip-1', 'alloc-1', TRUE, FALSE, '', 'Included', 0.00, 'grp-1', TRUE, '', '{}', 'O+', 'Low'),
  ('y-102', 'pkg-1', 'Gangadhar Shastri', 69, 'Male', '9422031122', 'Individual', 'Aadhaar Card', '9288-1299-4055', 'Nashik', '{"name":"Vinayak Shastri","phone":"9011223344","relation":"Son"}', 'Partial', 20000.00, 35000.00, 'trip-1', 'alloc-2', TRUE, FALSE, '', 'Included', 0.00, 'grp-1', FALSE, '', '{}', 'A+', 'Medium'),
  ('y-103', 'pkg-2', 'Nirmala Devi', 65, 'Female', '8989122334', 'Individual', 'PAN Card', 'ABCPD1234F', 'Mumbai', '{"name":"Rakesh Sharma","phone":"9440551100","relation":"Son-in-law"}', 'Paid', 18500.00, 18500.00, 'trip-3', 'alloc-3', TRUE, FALSE, '', 'Included', 0.00, 'grp-2', TRUE, '', '{}', 'B+', 'Low');

-- ============================================================
-- 12. Update yatri group leaders
-- ============================================================
UPDATE public.yatri_groups SET leader_yatri_id = 'y-101' WHERE id = 'grp-1';
UPDATE public.yatri_groups SET leader_yatri_id = 'y-103' WHERE id = 'grp-2';

-- ============================================================
-- 13. family_members
-- ============================================================
INSERT INTO public.family_members (yatri_id, name, age, gender, relationship, amount_paid) VALUES
  ('y-101', 'Sujata Joshi', 58, 'Female', 'Wife', 35000.00),
  ('y-101', 'Aditya Joshi', 28, 'Male', 'Son', 35000.00),
  ('y-103', 'Sunita Sharma', 38, 'Female', 'Daughter', 18500.00);

-- ============================================================
-- 14. yatri_payments
-- ============================================================
INSERT INTO public.yatri_payments (yatri_id, amount, date, time, method, remarks) VALUES
  ('y-101', 105000.00, '2026-07-09', '10:00 AM', 'UPI', 'Full payment'),
  ('y-102', 20000.00, '2026-07-09', '11:30 AM', 'Cash', 'Advance payment'),
  ('y-103', 18500.00, '2026-08-04', '02:15 PM', 'Net Banking', 'Full payment');

-- ============================================================
-- 15. yatri_attendance
-- ============================================================
INSERT INTO public.yatri_attendance (yatri_id, checkpoint_id, is_present) VALUES
  ('y-101', 'Haridwar Boarding', TRUE),
  ('y-102', 'Haridwar Boarding', TRUE),
  ('y-103', 'Varanasi Boarding', TRUE);

-- ============================================================
-- 16. yatri_seats
-- ============================================================
INSERT INTO public.yatri_seats (yatri_id, vehicle_trip_id, seat_number) VALUES
  ('y-101', 'trip-1', 1),
  ('y-102', 'trip-1', 5),
  ('y-103', 'trip-3', 12);

-- ============================================================
-- 17. yatri_beds
-- ============================================================
INSERT INTO public.yatri_beds (yatri_id, room_allocation_id, bed_index) VALUES
  ('y-101', 'alloc-1', 0),
  ('y-102', 'alloc-1', 1),
  ('y-103', 'alloc-3', 0);

-- ============================================================
-- 18. volunteers
-- ============================================================
INSERT INTO public.volunteers (id, package_id, name, phone, assigned_department, shift, duty_location, status, yatri_id, advance_amount) VALUES
  ('vol-1', 'pkg-1', 'Rahul Deshmukh', '9890123456', 'Transport', 'Morning (6 AM - 2 PM)', 'Haridwar Bus Station', 'On Duty', 'y-101', 500.00),
  ('vol-2', 'pkg-1', 'Sneha Kulkarni', '8877665544', 'Food', 'Evening (2 PM - 10 PM)', 'Annapurna Hall', 'On Duty', NULL, 0.00),
  ('vol-3', 'pkg-2', 'Vikram Singh', '7020112233', 'Medical', 'Night (10 PM - 6 AM)', 'Emergency Clinic', 'Off Duty', NULL, 1000.00);

-- ============================================================
-- 19. expenses
-- ============================================================
INSERT INTO public.expenses (id, package_id, department, description, amount, date, status, vendor, type, donation_from, donated_to, through_whom, volunteer_id, payee_yatri_id) VALUES
  ('exp-1', 'pkg-1', 'Food', 'Lunch (Day 1)', 14500.00, '2026-07-10', 'Approved', 'Maa Annapurna Kitchen', 'expense', '', '', NULL, NULL, NULL),
  ('exp-2', 'pkg-1', 'Transport', 'Fuel - Bus 1', 8000.00, '2026-07-10', 'Approved', 'Barkot Fuel Station', 'expense', '', '', NULL, 'vol-1', NULL),
  ('exp-3', 'pkg-2', 'Medical', 'First Aid Kits', 3500.00, '2026-08-05', 'Pending', 'Varanasi Pharmacy', 'expense', '', '', NULL, NULL, NULL);

-- ============================================================
-- 20. incomes
-- ============================================================
INSERT INTO public.incomes (id, package_id, type, received_from, amount, date, mode, description, linked_yatri_id) VALUES
  ('inc-1', 'pkg-1', 'Donation', 'Suresh Gupta', 50000.00, '2026-07-08', 'Cheque', 'General Donation', NULL),
  ('inc-2', 'pkg-1', 'Booking Fee', 'Ramchandra Joshi', 105000.00, '2026-07-09', 'UPI', 'Yatri Booking payment', 'y-101'),
  ('inc-3', 'pkg-2', 'Booking Fee', 'Nirmala Devi', 18500.00, '2026-08-04', 'Net Banking', 'Yatri Booking payment', 'y-103');

-- ============================================================
-- 21. announcements
-- ============================================================
INSERT INTO public.announcements (id, package_id, title, content, time, priority) VALUES
  ('ann-1', 'pkg-1', 'Bus 1 Boarding Notice', 'Saffron Express Bus 1 is starting boarding at Janki Chatti.', '2026-07-11 15:45:00+05:30', 'Urgent'),
  ('ann-2', 'pkg-1', 'Evening Bhajan Sandhya', 'Bhajan Sandhya and Swami ji Pravachan will start at 6:30 PM.', '2026-07-11 17:00:00+05:30', 'Normal'),
  ('ann-3', 'pkg-2', 'Welcome Note to Yatris', 'Welcome to Ayodhya Dham Yatra Tour.', '2026-08-05 08:00:00+05:30', 'Normal');

-- ============================================================
-- 22. medical_incidents
-- ============================================================
INSERT INTO public.medical_incidents (id, package_id, yatri_id, yatri_name, symptoms, treatment, doctor_name, status, date) VALUES
  ('med-1', 'pkg-1', 'y-102', 'Gangadhar Shastri', 'Slight breathlessness', 'Administered oxygen', 'Dr. S. K. Maurya', 'Treated', '2026-07-11'),
  ('med-2', 'pkg-1', 'y-101', 'Ramchandra Joshi', 'Mild headache', 'Given paracetamol', 'Dr. S. K. Maurya', 'Treated', '2026-07-11'),
  ('med-3', 'pkg-2', 'y-103', 'Nirmala Devi', 'Fever', 'Consultation & rest', 'Dr. R. K. Varma', 'Under Observation', '2026-08-06');

-- ============================================================
-- 23. lost_and_found
-- ============================================================
INSERT INTO public.lost_and_found (id, item_name, description, category, yatri_id, yatri_name, yatri_phone, status, reported_date, location, claimed_by) VALUES
  ('lf-1', 'Mobile Phone', 'Samsung Galaxy S22', 'Electronics', 'y-101', 'Ramchandra Joshi', '9822304122', 'Lost', '2026-07-11', 'Ashram Lobby', ''),
  ('lf-2', 'Water Bottle', 'Stainless Steel Bottle', 'Personal Items', 'y-102', 'Gangadhar Shastri', '9422031122', 'Found', '2026-07-11', 'Bus 1 Seat 5', ''),
  ('lf-3', 'Wallet', 'Leather wallet with cards', 'Valuables', NULL, 'Unknown Yatri', '', 'Claimed', '2026-07-12', 'Temple Counter', 'Ramchandra Joshi');
