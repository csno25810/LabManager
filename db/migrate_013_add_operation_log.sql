-- マイグレーション 013: 操作ログ（論文 6.2.4）
-- 文献の登録・編集・削除・取込、日直情報の登録などを残す。
-- duty_edit_log（出席状況編集）と touch_edit_log（タッチ履歴編集）は消さない。

USE felica;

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

SHOW TABLES LIKE 'operation_log';
SHOW TABLES LIKE 'duty_edit_log';
SHOW TABLES LIKE 'touch_edit_log';
