/*
 q1:

a) A University has Departments. If the university is closed, 
        the departments no longer exist. 
            => composition
            =>  Lifetime لل Department مرتبط بالـ University لو الكل انتهى الجزء ينتهي.

 b) A Driver uses a Car. The driver does not own the car.
            => association
            => العلاقة هنا uses فقط لا ملكية ولا ارتباط دائم
 
 c) A Dog is an Animal.
            => inheritance
            => Dog is-a Animal.

d) A Team has Players. If the team is deleted, the players still exist.
            => aggregation
            => ملكية ضعيفة Players مستقلين عن Team

e) A method receives a Logger as a parameter and calls it inside the method only.
            => dependency
            => اعتماد مؤقت العلاقة موجودة أثناء تنفيذ الميثود فقط




q2:
a) A parent class has a protected field. Can a child class in a different assembly access it? 
    What about through an object instance from outside?

        => نعم، إذا كانت ترث من الكلاس الأب
        => لا يمكن الوصول له من خلال object instance من خارج الكلاس أو خارج inheritance


b) What is the difference between protected internal and private protected?

        => protected internal = إما نفس assembly أو subclass
        => private protected = لازم الاتنين معًا (Subclass + نفس assembly)

c) What does the sealed keyword do when applied to a class? 
    What about when applied to a method?

        => عند تطبيقها على Class:
             تمنع أي class من الوراثة منها

        => عند تطبيقها على Method:
             تمنع override في أي subclass لاحق
 
 */