-- マイグレーション 014: 日直回数の調整月（論文 6.2.1）
-- 指定した年月だけ、自動割り振りで担当回数を寄せる。
-- 既存の duty_schedule 行は消さない。

USE felica;

CREATE TABLE IF NOT EXISTS duty_adjust_month (
    adjust_year  INT NOT NULL,
    adjust_month INT NOT NULL,
    PRIMARY KEY (adjust_year, adjust_month)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

SHOW TABLES LIKE 'duty_adjust_month';
SHOW TABLES LIKE 'duty_schedule';
