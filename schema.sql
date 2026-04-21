-- ============================================================
-- Student Community Platform — MySQL Database Schema
-- University of Greenwich | COMP 1682
-- ============================================================

CREATE DATABASE IF NOT EXISTS student_platform
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE student_platform;

-- ============================================================
-- CATEGORIES
-- ============================================================
CREATE TABLE categories (
  category_id   INT           NOT NULL AUTO_INCREMENT,
  name          VARCHAR(100)  NOT NULL,
  PRIMARY KEY (category_id)
);

INSERT INTO categories (name) VALUES
  ('Textbooks'),
  ('Electronics'),
  ('Furniture'),
  ('Clothing'),
  ('Kitchen'),
  ('Sports'),
  ('Other');

-- ============================================================
-- USERS
-- ============================================================
CREATE TABLE users (
  user_id           INT           NOT NULL AUTO_INCREMENT,
  university_email  VARCHAR(255)  NOT NULL UNIQUE,
  password_hash     VARCHAR(255)  NOT NULL,
  full_name         VARCHAR(150)  NOT NULL,
  role              ENUM('student','admin') NOT NULL DEFAULT 'student',
  is_verified       TINYINT(1)    NOT NULL DEFAULT 0,
  verify_token      VARCHAR(255)  NULL,
  created_at        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (user_id),
  INDEX idx_email (university_email)
);

-- ============================================================
-- LISTINGS
-- ============================================================
CREATE TABLE listings (
  listing_id    INT             NOT NULL AUTO_INCREMENT,
  user_id       INT             NOT NULL,
  category_id   INT             NOT NULL,
  title         VARCHAR(200)    NOT NULL,
  description   TEXT            NOT NULL,
  price         DECIMAL(10,2)   NOT NULL,
  item_condition ENUM('new','like_new','good','fair','poor') NOT NULL,
  status        ENUM('active','sold','removed') NOT NULL DEFAULT 'active',
  created_at    DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at    DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (listing_id),
  CONSTRAINT fk_listing_user     FOREIGN KEY (user_id)     REFERENCES users(user_id)      ON DELETE CASCADE,
  CONSTRAINT fk_listing_category FOREIGN KEY (category_id) REFERENCES categories(category_id),
  INDEX idx_status   (status),
  INDEX idx_category (category_id),
  INDEX idx_price    (price)
);

-- ============================================================
-- IMAGES
-- ============================================================
CREATE TABLE images (
  image_id    INT           NOT NULL AUTO_INCREMENT,
  listing_id  INT           NOT NULL,
  file_path   VARCHAR(500)  NOT NULL,
  is_primary  TINYINT(1)    NOT NULL DEFAULT 0,
  uploaded_at DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (image_id),
  CONSTRAINT fk_image_listing FOREIGN KEY (listing_id) REFERENCES listings(listing_id) ON DELETE CASCADE,
  INDEX idx_listing (listing_id)
);

-- ============================================================
-- MESSAGES
-- ============================================================
CREATE TABLE messages (
  message_id  INT       NOT NULL AUTO_INCREMENT,
  sender_id   INT       NOT NULL,
  receiver_id INT       NOT NULL,
  listing_id  INT       NOT NULL,
  content     TEXT      NOT NULL,
  is_read     TINYINT(1) NOT NULL DEFAULT 0,
  sent_at     DATETIME  NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (message_id),
  CONSTRAINT fk_msg_sender   FOREIGN KEY (sender_id)   REFERENCES users(user_id)    ON DELETE CASCADE,
  CONSTRAINT fk_msg_receiver FOREIGN KEY (receiver_id) REFERENCES users(user_id)    ON DELETE CASCADE,
  CONSTRAINT fk_msg_listing  FOREIGN KEY (listing_id)  REFERENCES listings(listing_id) ON DELETE CASCADE,
  INDEX idx_receiver (receiver_id),
  INDEX idx_listing_msg (listing_id)
);

-- ============================================================
-- HOUSING POSTS
-- ============================================================
CREATE TABLE housing_posts (
  post_id         INT             NOT NULL AUTO_INCREMENT,
  user_id         INT             NOT NULL,
  title           VARCHAR(200)    NOT NULL,
  description     TEXT            NOT NULL,
  rent            DECIMAL(10,2)   NOT NULL,
  location        VARCHAR(255)    NOT NULL,
  available_from  DATE            NOT NULL,
  status          ENUM('active','filled','removed') NOT NULL DEFAULT 'active',
  created_at      DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (post_id),
  CONSTRAINT fk_housing_user FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
  INDEX idx_housing_status (status),
  INDEX idx_housing_rent   (rent)
);

-- ============================================================
-- FAVOURITES
-- ============================================================
CREATE TABLE favourites (
  favourite_id  INT       NOT NULL AUTO_INCREMENT,
  user_id       INT       NOT NULL,
  listing_id    INT       NOT NULL,
  saved_at      DATETIME  NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (favourite_id),
  UNIQUE KEY uq_favourite (user_id, listing_id),
  CONSTRAINT fk_fav_user    FOREIGN KEY (user_id)    REFERENCES users(user_id)       ON DELETE CASCADE,
  CONSTRAINT fk_fav_listing FOREIGN KEY (listing_id) REFERENCES listings(listing_id) ON DELETE CASCADE
);

-- ============================================================
-- REPORTS
-- ============================================================
CREATE TABLE reports (
  report_id       INT       NOT NULL AUTO_INCREMENT,
  reporter_id     INT       NOT NULL,
  listing_id      INT       NULL,
  housing_post_id INT       NULL,
  reason          TEXT      NOT NULL,
  status          ENUM('pending','reviewed','resolved') NOT NULL DEFAULT 'pending',
  created_at      DATETIME  NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (report_id),
  CONSTRAINT fk_report_reporter FOREIGN KEY (reporter_id)     REFERENCES users(user_id)          ON DELETE CASCADE,
  CONSTRAINT fk_report_listing  FOREIGN KEY (listing_id)      REFERENCES listings(listing_id)    ON DELETE CASCADE,
  CONSTRAINT fk_report_housing  FOREIGN KEY (housing_post_id) REFERENCES housing_posts(post_id)  ON DELETE CASCADE,
  INDEX idx_report_status (status)
);

-- ============================================================
-- SEED DATA (mock only — no real personal data)
-- ============================================================
INSERT INTO users (university_email, password_hash, full_name, role, is_verified) VALUES
  ('a.student@greenwich.ac.uk',  '$2b$12$mockhashaaa', 'Alice Student',  'student', 1),
  ('b.student@greenwich.ac.uk',  '$2b$12$mockhashbbb', 'Bob Student',    'student', 1),
  ('admin@greenwich.ac.uk',      '$2b$12$mockhashccc', 'Platform Admin', 'admin',   1);

INSERT INTO listings (user_id, category_id, title, description, price, item_condition) VALUES
  (1, 1, 'Maths Textbook — Stewart Calculus 8th Ed', 'Barely used, no highlights.', 25.00, 'like_new'),
  (2, 2, 'Dell Monitor 24"',  'HDMI and DisplayPort, works perfectly.', 80.00, 'good');

INSERT INTO housing_posts (user_id, title, description, rent, location, available_from) VALUES
  (1, 'Double room in shared house — Greenwich SE10',
   'Friendly household, 5 min walk to campus. Bills included.', 750.00, 'Greenwich, SE10', '2026-07-01');
