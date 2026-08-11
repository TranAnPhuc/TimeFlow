\# TimeFlow Database



Database Engine:



PostgreSQL



\---



\# 1. Naming Convention



Table:



snake\_case



Example:



tasks

daily\_reviews

user\_habits



Column:



snake\_case



Example:



created\_at

start\_time

task\_date



Primary Key:



id



Foreign Key:



{table}\_id



Example:



user\_id

goal\_id



\---



\# 2. Table: tasks



Purpose:



Lưu các công việc được lên kế hoạch.



\## Columns



| Column | Type | Description |

|---|---|---|

| id | bigint | Primary Key |

| title | varchar(200) | Task title |

| description | text | Task description |

| task\_date | date | Ngày thực hiện |

| start\_time | time | Giờ bắt đầu |

| end\_time | time | Giờ kết thúc |

| status | varchar(30) | Trạng thái |

| created\_at | timestamp | Ngày tạo |

| updated\_at | timestamp | Ngày cập nhật |



\---



\# 3. Task Status



Các trạng thái:



planned



in\_progress



completed



skipped



\---



\# 4. Initial SQL



CREATE TABLE tasks

(

&#x20;   id BIGSERIAL PRIMARY KEY,



&#x20;   title VARCHAR(200) NOT NULL,



&#x20;   description TEXT,



&#x20;   task\_date DATE NOT NULL,



&#x20;   start\_time TIME,



&#x20;   end\_time TIME,



&#x20;   status VARCHAR(30) NOT NULL DEFAULT 'planned',



&#x20;   created\_at TIMESTAMP NOT NULL DEFAULT CURRENT\_TIMESTAMP,



&#x20;   updated\_at TIMESTAMP NOT NULL DEFAULT CURRENT\_TIMESTAMP

);



\---



\# 5. Future Tables



Các bảng dự kiến:



users



goals



habits



habit\_logs



daily\_reviews



focus\_sessions



categories



\---



\# 6. Relationships



Future:



users

&#x20; |

&#x20; └── tasks



users

&#x20; |

&#x20; └── goals

&#x20;      |

&#x20;      └── tasks



users

&#x20; |

&#x20; └── habits

&#x20;      |

&#x20;      └── habit\_logs



\---



\# 7. Database Rules



Không tự ý thay đổi database schema mà không cập nhật DATABASE.md.



Mỗi thay đổi schema cần ghi rõ:



\- Table thay đổi

\- Column thay đổi

\- Lý do

\- Migration SQL

