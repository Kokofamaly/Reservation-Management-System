import { useMutation } from "@tanstack/react-query";
import { useState } from "react";


export function RegisterPage(){
    const [name, setName] = useState<string>();
    const [email, setEmail] = useState<string>();
    const [password, setPassword] = useState<string>();

    const registerMutation = useMutation();

    return (<>
        <div>
            <div>
                <input type="text" placeholder="Name" value={name} onChange={e => setName(e.target.value)} />
                <input type="email" placeholder="Email" value={email} onChange={e => setEmail(e.target.value)}/>
                <input type="password" placeholder="Password" onChange={e => setPassword(e.target.value)} />
            </div>
            <div>
                <button>Register</button>
                <button>Back</button>
            </div>
        </div>
    </>);
}