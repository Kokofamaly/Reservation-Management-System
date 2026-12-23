import { useState } from "react";


export function LoginPage(){
    const [email, setEmail] = useState<string>();
    const [password, setPassword] = useState<string>();

    const loginMutation = useMutation();

    return (<>
        <div>
            <div>
                <input type="email" placeholder="Email" value={email} onChange={e => setEmail(e.target.value)}/>
                <input type="password" placeholder="Password" onChange={e => setPassword(e.target.value)} />
            </div>
            <div>
                <button>Login</button>
                <button>Back</button>
            </div>
        </div>
    </>);
}