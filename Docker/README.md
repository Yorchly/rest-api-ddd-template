# Requisites
Docker have to be installed on your system. More information -> [Docker documentation](https://docs.docker.com/get-started/get-docker/)

# Running docker compose
Place yourself in the root directory of the project: `<path_to_project>\rest-api-ddd-template`. Then, you have to open a powershell and write the following command:

`docker compose -f Docker/docker-compose.yaml --env-file Docker/dev.env up -d --build`

This is the recommended way of building and running the project since the REST API project depends on database.

# Running template-dotnet.dockerfile
First of all you have to open a powershell in the root directory of the project: `<path_to_project>\rest-api-ddd-template`. Also, you will have to docker desktop in order to get docker running. This guide is for building and running the images and containers in Windows.

## Build the image
`docker build -t template -f .\Docker\template-dotnet.dockerfile .`

## Run the container
`docker run -p 8080:8080 template -e ASPNETCORE_URLS=http://+:8080 -e ASPNETCORE_ENVIRONMENT=Docker`

## Using API Rest via browser
1. Open your favorite browser.
2. Access to `http://localhost:8080/scalar/` url.
3. Enjoy of Scalar to test the endpoints.

# Running template-database.dockerfile
As I said before, you will have to open a powershell in the root directory of the project: `<path_to_project>\rest-api-ddd-template`.

## Build the image
`docker build -f .\Docker\template-database.dockerfile -t template-database .`

## Run the container
`docker run -d --name template-database -p 5432:5432 -e POSTGRES_USER=admin -e POSTGRES_PASSWORD=admin -e POSTGRES_DB=template.db template-database`