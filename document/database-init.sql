-- Supermarket Survey System schema

-- Store supermarket outlets
CREATE TABLE outlets (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    code        VARCHAR(20)  NOT NULL UNIQUE,
    name        VARCHAR(150) NOT NULL,
    address     VARCHAR(255) NOT NULL,
    city        VARCHAR(100) NOT NULL,
    region      VARCHAR(100) NOT NULL,
    created_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Merchandiser accounts
CREATE TABLE merchandisers (
    id                  INT AUTO_INCREMENT PRIMARY KEY,
    username            VARCHAR(50)  NOT NULL UNIQUE,
    password_hash       VARCHAR(255) NOT NULL,
    full_name           VARCHAR(150) NOT NULL,
    age                 INT          NOT NULL,
    email               VARCHAR(150) NULL,
    phone               VARCHAR(30)  NULL,
    assigned_outlet_id  INT          NOT NULL,
    is_active           TINYINT(1)   NOT NULL DEFAULT 1,
    created_at          DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_merchandiser_outlet
        FOREIGN KEY (assigned_outlet_id) REFERENCES outlets(id)
);

-- Survey meta and definitions
CREATE TABLE surveys (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    title       VARCHAR(200) NOT NULL,
    description TEXT         NULL,
    is_active   TINYINT(1)   NOT NULL DEFAULT 1,
    created_by  INT          NULL,
    created_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_survey_creator
        FOREIGN KEY (created_by) REFERENCES merchandisers(id)
);

-- Questions belonging to surveys
CREATE TABLE questions (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    survey_id       INT          NOT NULL,
    question_text   TEXT         NOT NULL,
    question_order  INT          NOT NULL DEFAULT 1,
    is_required     TINYINT(1)   NOT NULL DEFAULT 1,
    created_at      DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_question_survey
        FOREIGN KEY (survey_id) REFERENCES surveys(id) ON DELETE CASCADE
);

-- Possible options for each question
CREATE TABLE answer_options (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    question_id     INT          NOT NULL,
    option_key      CHAR(1)      NOT NULL,
    option_text     VARCHAR(255) NOT NULL,
    option_order    INT          NOT NULL DEFAULT 1,
    CONSTRAINT fk_option_question
        FOREIGN KEY (question_id) REFERENCES questions(id) ON DELETE CASCADE,
    CONSTRAINT uq_question_option_key UNIQUE (question_id, option_key)
);

-- Survey respondents (demographic info)
CREATE TABLE respondents (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    full_name       VARCHAR(150) NOT NULL,
    age             INT          NULL,
    gender          VARCHAR(20)  NULL,
    email           VARCHAR(150) NULL,
    phone           VARCHAR(30)  NULL,
    occupation      VARCHAR(100) NULL,
    income_range    VARCHAR(50)  NULL,
    residence_area  VARCHAR(150) NULL,
    created_at      DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Each completed survey response/interview
CREATE TABLE survey_responses (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    survey_id       INT          NOT NULL,
    respondent_id   INT          NOT NULL,
    merchandiser_id INT          NOT NULL,
    outlet_id       INT          NOT NULL,
    survey_date     DATE         NOT NULL,
    notes           TEXT         NULL,
    created_at      DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_response_survey
        FOREIGN KEY (survey_id) REFERENCES surveys(id),
    CONSTRAINT fk_response_respondent
        FOREIGN KEY (respondent_id) REFERENCES respondents(id),
    CONSTRAINT fk_response_merchandiser
        FOREIGN KEY (merchandiser_id) REFERENCES merchandisers(id),
    CONSTRAINT fk_response_outlet
        FOREIGN KEY (outlet_id) REFERENCES outlets(id)
);

-- Composite index for report filters
CREATE INDEX IX_survey_responses_survey_id_survey_date_outlet_id
    ON survey_responses (survey_id, survey_date, outlet_id);

-- Stores selected answers per question, per response
CREATE TABLE response_answers (
    id                  INT AUTO_INCREMENT PRIMARY KEY,
    survey_response_id  INT NOT NULL,
    question_id         INT NOT NULL,
    answer_option_id    INT NOT NULL,
    created_at          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_ra_response
        FOREIGN KEY (survey_response_id) REFERENCES survey_responses(id) ON DELETE CASCADE,
    CONSTRAINT fk_ra_question
        FOREIGN KEY (question_id) REFERENCES questions(id),
    CONSTRAINT fk_ra_option
        FOREIGN KEY (answer_option_id) REFERENCES answer_options(id),
    CONSTRAINT uq_response_question UNIQUE (survey_response_id, question_id)
);

-- Demo data
INSERT INTO outlets (code, name, address, city, region) VALUES
('OUT-001', 'Central Mall Supermarket', '123 Main Street', 'Kuala Lumpur', 'Central'),
('OUT-002', 'North Point Hypermarket', '45 North Avenue', 'Penang', 'North');

-- Default password is placeholder; real hash seeded by API
INSERT INTO merchandisers (username, password_hash, full_name, age, email, phone, assigned_outlet_id) VALUES
('alice', '$2a$11$placeholder_will_be_set_by_api', 'Alice Tan', 28, 'alice@survey.com', '60123456789', 1),
('bob', '$2a$11$placeholder_will_be_set_by_api', 'Bob Lee', 32, 'bob@survey.com', '60987654321', 2);

INSERT INTO surveys (title, description, created_by) VALUES
('Customer Product Preference Survey', 'Understand product preferences and buying behavior', 1);

INSERT INTO questions (survey_id, question_text, question_order, is_required) VALUES
(1, 'Do you like to eat chocolate?', 1, 1),
(1, 'How often do you shop at this supermarket?', 2, 1),
(1, 'Which product category do you buy most often?', 3, 1);

INSERT INTO answer_options (question_id, option_key, option_text, option_order) VALUES
(1, 'A', 'Yes', 1),
(1, 'B', 'No', 2),
(2, 'A', 'Daily', 1),
(2, 'B', 'Weekly', 2),
(2, 'C', 'Monthly', 3),
(2, 'D', 'Rarely', 4),
(3, 'A', 'Fresh Produce', 1),
(3, 'B', 'Dairy & Frozen', 2),
(3, 'C', 'Snacks & Beverages', 3),
(3, 'D', 'Household Items', 4);
