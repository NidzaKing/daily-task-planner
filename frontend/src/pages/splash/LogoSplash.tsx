import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import theLogo from '../../assets/logo.png'
import './LogoSplash.css'

const LogoSplash = () => {
  const navigate = useNavigate()
  const [isSplit, setIsSplit] = useState(false)

  useEffect(() => {
    const splitTimer = setTimeout(() => setIsSplit(true), 100)
    // Neprijavljenog korisnika /tasks sam prebacuje na /login.
    const navigateTimer = setTimeout(() => navigate('/tasks', { replace: true }), 2000)

    return () => {
      clearTimeout(splitTimer)
      clearTimeout(navigateTimer)
    }
  }, [navigate])

  return (
    <div className="logo-split-wrapper">
      <div className={`half left ${isSplit ? 'split-left' : ''}`}>
        <img src={theLogo} alt="Logo left half" />
      </div>
      <div className={`half right ${isSplit ? 'split-right' : ''}`}>
        <img src={theLogo} alt="Logo right half" />
      </div>
    </div>
  )
}

export default LogoSplash