/* global scope
 */
let companyName="Chubb";
function displayCompany(){
    console.log(companyName);
}
displayCompany();
console.log(companyName);


/* function scope
 */
function displayEmployee(){
    let companyName="Chubb";
    console.log(companyName);
}
displayEmployee();

// console.log(companyName); // This will throw an error because companyName is function scoped

/* block scope  
 */
if(true){
    let companyName="Chubb";
    console.log(companyName);
}
// console.log(companyName); // This will throw an error because companyName is block scoped

