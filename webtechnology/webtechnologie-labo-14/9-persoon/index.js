import data from './person.json' with {type:"json"}

console.log(data.firstname);

for(let name of data.hobbies)
{
    console.log(`${name}`);
}