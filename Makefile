HOME = /home/dbotelho
SQL_SERVER_DATA = $(HOME)/see-sharp/data/sql_server

all:
	mkdir -p $(SQL_SERVER_DATA)
	docker compose up -d
	@echo "\033[32mApplication succesfully started!\033[0m"

down:
	docker compose down
	@echo "\033[32mApplication succesfully shutdown...\033[0m"

watcher:
	cd backend && dotnet watch run

restart:
	docker compose down; docker compose up -d

.PHONY: all down watcher restart