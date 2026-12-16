###############################
# Common defaults/definitions #
###############################

# Checks two given strings for equality.
eq = $(if $(or $(1),$(2)),$(and $(findstring $(1),$(2)),\
                                $(findstring $(2),$(1))),1)




###########
# Aliases #
###########

down: docker.down


up: docker.up


migrate: db.migrate




###################
# Docker commands #
###################

# Stop Docker Compose environment and remove all related containers.
#
# Usage:
#	make docker.down

docker.down:
	-docker compose down --rmi=local -v


# Run Docker Compose environment.
#
# Usage:
#	make docker.up [( [background=no]
#	                | background=yes [log=(no|yes)] )]

docker.up: docker.down
	docker compose up --build \
		$(if $(call eq,$(background),yes),-d,--abort-on-container-exit)
ifeq ($(background),yes)
ifeq ($(log),yes)
	docker compose logs -f
endif
endif




###########################
# Database migrations     #
###########################

# Apply EF Core migrations to the database from DATABASE_URL (or
# ConnectionStrings:Wallet in appsettings.json).
#
# Usage:
#	make db.migrate

db.migrate:
	cd WebApp && dotnet ef database update




##################
# .PHONY section #
##################

.PHONY: down up migrate \
        docker.down docker.up db.migrate
