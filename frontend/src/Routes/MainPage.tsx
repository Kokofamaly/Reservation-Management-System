import { useNavigate } from 'react-router';
import './MainPage.css';

export function MainPage(){
    const navigate = useNavigate();

    return (
        <div className="main-page">
            <button onClick={() => navigate('/login')} className="btn btn-primary">
                Login
            </button>
            <button onClick={() => navigate('/register')} className="btn btn-secondary">
                Register
            </button>
        </div>
    );
}
