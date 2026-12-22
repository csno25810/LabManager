-- LabManager: 研究室統合管理システム スキーマ定義
-- 自宅PCでの開発用ローカルDB、および研究室DBの再現に使用する

CREATE DATABASE IF NOT EXISTS felica
    DEFAULT CHARACTER SET utf8mb4
    DEFAULT COLLATE utf8mb4_unicode_ci;

USE felica;

-- 研究生情報
CREATE TABLE IF NOT EXISTS personal_info (
    student_id    VARCHAR(20)  NOT NULL,
    name          VARCHAR(50)  NOT NULL,
    mail          VARCHAR(40)  NOT NULL,
    penalty_count INT          NOT NULL DEFAULT 0,
    PRIMARY KEY (student_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- NFCチップと学籍番号の対応
CREATE TABLE IF NOT EXISTS chip_list (
    chip_id    VARCHAR(50) NOT NULL,
    student_id VARCHAR(20) NOT NULL,
    system_id  VARCHAR(10) NOT NULL,
    PRIMARY KEY (chip_id),
    KEY idx_chip_list_student (student_id),
    CONSTRAINT fk_chip_list_student
        FOREIGN KEY (student_id) REFERENCES personal_info(student_id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- タッチ履歴
CREATE TABLE IF NOT EXISTS touch_log (
    id          INT          NOT NULL AUTO_INCREMENT,
    time_stamp  DATETIME     NOT NULL,
    terminal_id VARCHAR(10)  NOT NULL,
    chip_id     VARCHAR(50)  NOT NULL,
    PRIMARY KEY (id),
    KEY idx_touch_log_chip (chip_id),
    KEY idx_touch_log_time (time_stamp),
    CONSTRAINT fk_touch_log_chip
        FOREIGN KEY (chip_id) REFERENCES chip_list(chip_id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- タッチ履歴の手動編集ログ（Form17。既存DBは migrate_011）
CREATE TABLE IF NOT EXISTS touch_edit_log (
    id              INT          NOT NULL AUTO_INCREMENT,
    edited_at       DATETIME     NOT NULL,
    action          VARCHAR(10)  NOT NULL,
    touch_id        INT          NULL,
    student_id      VARCHAR(20)  NOT NULL,
    chip_id         VARCHAR(50)  NULL,
    old_time_stamp  DATETIME     NULL,
    new_time_stamp  DATETIME     NULL,
    terminal_id     VARCHAR(10)  NULL,
    PRIMARY KEY (id),
    KEY idx_touch_edit_time (edited_at),
    KEY idx_touch_edit_student (student_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- 日直スケジュール
-- duty_status:   0=未出席 / 1=出席 / 2=遅刻
-- duty_type:     '0'=通常日直 / '1'=罰直
-- penalty_count: 当該日の罰直カウント (旧コードの Form9 等が duty_schedule から直接参照する)
CREATE TABLE IF NOT EXISTS duty_schedule (
    duty_date     DATE         NOT NULL,
    student_id    VARCHAR(20)  NOT NULL,
    duty_status   INT          NOT NULL DEFAULT 0,
    penalty_count INT          NOT NULL DEFAULT 0,
    duty_type     VARCHAR(10)  NOT NULL DEFAULT '0',
    PRIMARY KEY (duty_date, student_id),
    KEY idx_duty_student (student_id),
    CONSTRAINT fk_duty_student
        FOREIGN KEY (student_id) REFERENCES personal_info(student_id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 日誌（Form6 が使用）
-- 研究室DB (MySQL 5.1) と同じ列名に合わせる。dialy_date は旧DBの typo を踏襲。
CREATE TABLE IF NOT EXISTS diary_log (
    student_id  VARCHAR(20)  NOT NULL,
    dialy_date  DATE         NOT NULL,
    title       VARCHAR(255) NOT NULL,
    content     TEXT         NOT NULL,
    KEY idx_diary_student (student_id),
    KEY idx_diary_date (dialy_date)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 研究進捗（個人カルテ）。日誌 diary_log とは別。
CREATE TABLE IF NOT EXISTS progress_log (
    id            INT          NOT NULL AUTO_INCREMENT,
    student_id    VARCHAR(20)  NOT NULL,
    progress_date DATE         NOT NULL,
    title         VARCHAR(255) NOT NULL,
    content       TEXT         NOT NULL,
    PRIMARY KEY (id),
    KEY idx_progress_student (student_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 操作ログ（論文 6.2.4）。文献操作と日直情報の登録などを残す。
-- duty_edit_log は出席状況編集、touch_edit_log はタッチ履歴編集であり、この表とは別。
CREATE TABLE IF NOT EXISTS operation_log (
    id           INT          NOT NULL AUTO_INCREMENT,
    operated_at  DATETIME     NOT NULL,
    actor        VARCHAR(80)  NOT NULL,
    action       VARCHAR(40)  NOT NULL,
    target       VARCHAR(120) NOT NULL DEFAULT '',
    summary      TEXT         NOT NULL,
    PRIMARY KEY (id),
    KEY idx_operation_log_time (operated_at),
    KEY idx_operation_log_action (action)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 文献管理（Form8 が使用）
-- 研究室DB (MySQL 5.1) の DESCRIBE 結果に合わせる。
-- student_id は個人カルテ用。空なら研究室全体の登録（Form8）のまま。
CREATE TABLE IF NOT EXISTS references_list (
    id             INT          NOT NULL AUTO_INCREMENT,
    student_id     VARCHAR(20)  NOT NULL DEFAULT '',
    title          VARCHAR(255) NOT NULL,
    author         VARCHAR(255) NOT NULL,
    thesis_type    VARCHAR(255) NULL,
    year           VARCHAR(11)  NOT NULL,
    notes          TEXT         NOT NULL,
    url            VARCHAR(255) NULL,
    site_name      VARCHAR(255) NULL,
    open_date      VARCHAR(11)  NOT NULL,
    reference_type VARCHAR(10)  NULL,
    pages          VARCHAR(50)  NOT NULL,
    genre          VARCHAR(50)  NOT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 曜日別日直担当（最大2名/曜日）
CREATE TABLE IF NOT EXISTS duty_weekday_roster (
    weekday    TINYINT      NOT NULL COMMENT '1=月 … 5=金',
    slot       TINYINT      NOT NULL COMMENT '1 or 2',
    student_id VARCHAR(20)  NOT NULL DEFAULT '',
    PRIMARY KEY (weekday, slot)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- 日直回数の調整月（論文 6.2.1）。指定した年月だけ自動割り振りで回数を寄せる。
CREATE TABLE IF NOT EXISTS duty_adjust_month (
    adjust_year  INT NOT NULL,
    adjust_month INT NOT NULL,
    PRIMARY KEY (adjust_year, adjust_month)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 研究室カレンダー（授業日・予定メモ）
CREATE TABLE IF NOT EXISTS lab_calendar_day (
    calendar_date DATE         NOT NULL,
    is_class_day  TINYINT(1)   NOT NULL DEFAULT 0,
    memo          VARCHAR(12)  NOT NULL DEFAULT '',
    PRIMARY KEY (calendar_date)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- マルチデバイス用ログイン（LabPortal）
-- パスワードはアプリ側で PBKDF2 ハッシュ。初期ユーザは LabPortal 初回起動で作成。
CREATE TABLE IF NOT EXISTS lab_user (
    login_id      VARCHAR(40)  NOT NULL,
    student_id    VARCHAR(20)  NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role          VARCHAR(20)  NOT NULL DEFAULT 'student',
    PRIMARY KEY (login_id),
    KEY idx_lab_user_student (student_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- アプリ用の専用ユーザー作成
-- 古い MySql.Data 5.0.9 と互換を取るため mysql_native_password を使用
CREATE USER IF NOT EXISTS 'labapp'@'localhost'
    IDENTIFIED WITH mysql_native_password BY 'labapp_pw';

GRANT SELECT, INSERT, UPDATE, DELETE, ALTER, CREATE, DROP, REFERENCES, INDEX
    ON felica.* TO 'labapp'@'localhost';
FLUSH PRIVILEGES;
