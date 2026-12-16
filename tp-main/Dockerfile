FROM node:alpine

WORKDIR /app

# Сначала зависимости и схема БД для кэширования слоёв
COPY package*.json ./
COPY prisma ./prisma/

RUN npm ci

# Копируем остальной код
COPY . .

# Генерируем клиент Prisma и собираем NestJS в папку dist
RUN npx prisma generate
RUN npm run build

CMD ["npm", "run", "start:prod"]
