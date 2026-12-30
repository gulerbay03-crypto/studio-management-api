-- 01_schema.sql kurulduktan sonra bir kez çalıştırın (silme/ekleme yetkileri).
GRANT INSERT, UPDATE (name), DELETE ON studio.rooms, studio.trainers, studio.lesson_types TO studio_backend;
GRANT DELETE ON studio.sessions, studio.members, studio.membership_dues TO studio_backend;
GRANT USAGE, SELECT ON SEQUENCE studio.rooms_id_seq, studio.trainers_id_seq, studio.lesson_types_id_seq TO studio_backend;
