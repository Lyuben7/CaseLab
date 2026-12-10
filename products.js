/*
  CASELAB - информация за продуктите
  Ако искаме да променим цена, име или описание, редактираме само тук.
  Цените са примерни и са в евро.
*/

const products = [
  {
    id: 'blush-bloom',
    name: 'Blush Bloom',
    category: 'Шарени',
    price: 12.99,
    color: 'Розов',
    material: 'Силикон',
    image: 'assets/blush-bloom.svg',
    description: 'Розов кейс с малки цветя и нежен дизайн.',
    details: 'Blush Bloom е за хората, които харесват цветни, но ненатрапчиви аксесоари. Дребните цветя придават характер на калъфа. Продуктът е примерен модел от учебната колекция.'
  },
  {
    id: 'lilac-dream',
    name: 'Lilac Dream',
    category: 'Пастелни',
    price: 9.99,
    color: 'Лилав',
    material: 'Силикон',
    image: 'assets/lilac-dream.svg',
    description: 'Изчистен кейс в светлолилав цвят.',
    details: 'Lilac Dream е семпло предложение без надписи и шарки. Подходящ е за хора, които обичат пастелни цветове и минималистичен стил.'
  },
  {
    id: 'cherry-pop',
    name: 'Cherry Pop',
    category: 'Шарени',
    price: 12.99,
    color: 'Розов и червен',
    material: 'TPU',
    image: 'assets/cherry-pop.svg',
    description: 'Свеж модел с черешки и розова основа.',
    details: 'Cherry Pop комбинира мек розов фон с малки червени череши. Дизайнът е весел и лесно се съчетава с ежедневни аксесоари.'
  },
  {
    id: 'cloud-nine',
    name: 'Cloud Nine',
    category: 'Пастелни',
    price: 10.99,
    color: 'Светлосин',
    material: 'Силикон',
    image: 'assets/cloud-nine.svg',
    description: 'Нежносин кейс с бели облаци.',
    details: 'Cloud Nine съчетава светлосин фон с бели облаци. Подходящ е за любителите на спокойните цветове и по-игривия дизайн.'
  },
  {
    id: 'crystal-clear',
    name: 'Crystal Clear',
    category: 'Изчистени',
    price: 7.99,
    color: 'Прозрачен',
    material: 'TPU',
    image: 'assets/crystal-clear.svg',
    description: 'Прозрачен кейс без допълнителни шарки.',
    details: 'Crystal Clear е предназначен за хора, които искат оригиналният цвят на телефона да остане видим. Визията е максимално семпла.'
  },
  {
    id: 'matcha-mood',
    name: 'Matcha Mood',
    category: 'Шарени',
    price: 11.99,
    color: 'Зелен',
    material: 'TPU',
    image: 'assets/matcha-mood.svg',
    description: 'Зелен кейс с геометричен мотив.',
    details: 'Matcha Mood използва различни зелени нюанси и шарка на карета. Моделът е подходящ за хора, които предпочитат земни цветове.'
  },
  {
    id: 'midnight-wave',
    name: 'Midnight Wave',
    category: 'Тъмни',
    price: 12.99,
    color: 'Тъмносин',
    material: 'Силикон',
    image: 'assets/midnight-wave.svg',
    description: 'Тъмен кейс с абстрактни цветни вълни.',
    details: 'Midnight Wave съчетава тъмен фон с лилави и сини линии. Той се отличава с контрастни цветове и динамична шарка.'
  },
  {
    id: 'peach-glow',
    name: 'Peach Glow',
    category: 'Пастелни',
    price: 9.99,
    color: 'Прасковен',
    material: 'Силикон',
    image: 'assets/peach-glow.svg',
    description: 'Мек прасковен цвят с плавен преход.',
    details: 'Peach Glow залага на топли цветове и плавни нюанси. Подходящ е за любителите на по-нежния и ненатрапчив стил.'
  },
  {
    id: 'bow-tique',
    name: 'Bow-tique',
    category: 'Шарени',
    price: 12.99,
    color: 'Розов',
    material: 'TPU',
    image: 'assets/bow-tique.svg',
    description: 'Розов кейс с декоративни панделки.',
    details: 'Bow-tique е вдъхновен от популярните малки декоративни мотиви. Панделките създават романтичен и отличителен вид.'
  },
  {
    id: 'daisy-days',
    name: 'Daisy Days',
    category: 'Шарени',
    price: 11.99,
    color: 'Жълт',
    material: 'Силикон',
    image: 'assets/daisy-days.svg',
    description: 'Жълт кейс с бели маргаритки.',
    details: 'Daisy Days е свеж модел с цветя върху жълт фон. Може да бъде добро допълнение към пролетна или лятна визия.'
  },
  {
    id: 'mocha-latte',
    name: 'Mocha Latte',
    category: 'Изчистени',
    price: 10.99,
    color: 'Кафяв и бежов',
    material: 'Силикон',
    image: 'assets/mocha-latte.svg',
    description: 'Бежово-кафяв модел с плавни линии.',
    details: 'Mocha Latte използва топли кафяви и бежови тонове. Дизайнът е семпъл и подходящ за хора, които обичат неутралните цветове.'
  },
  {
    id: 'starry-night',
    name: 'Starry Night',
    category: 'Тъмни',
    price: 11.99,
    color: 'Тъмнолилав',
    material: 'TPU',
    image: 'assets/starry-night.svg',
    description: 'Тъмнолилав кейс със звезди.',
    details: 'Starry Night е вдъхновен от нощното небе. Малките звезди се открояват върху тъмнолилавата основа.'
  }
];
