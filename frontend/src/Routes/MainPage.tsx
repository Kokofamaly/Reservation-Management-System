import { useNavigate } from 'react-router';

export function MainPage(){
    const navigate = useNavigate();

    return (
        <div>
            <button onClick={() => navigate('/login')}>Login</button>
            <button onClick={() => navigate('/register')}>Register</button>
        </div>
    );
}
