FROM node:20-alpine AS build
WORKDIR /app
COPY src/Firmeza.Client/package*.json ./
RUN npm install
COPY src/Firmeza.Client/ ./
ARG VITE_API_URL=http://localhost:5080
ENV VITE_API_URL=$VITE_API_URL
RUN npm run build

FROM nginx:1.27-alpine
COPY src/Firmeza.Client/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
