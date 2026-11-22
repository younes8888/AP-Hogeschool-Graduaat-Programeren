
const address = { street: "Lange Nieuwstraat", number: 14, city: "Antwerpen" };
const person  = { firstName: "Lena", lastName: "Peeters", age: 21 };

const addressFirstCopy = {...address};
addressFirstCopy.number = 99;

const contact = {...person,...address};


console.log("kopiee: ", addressFirstCopy);
console.log(person);
console.log(contact);

