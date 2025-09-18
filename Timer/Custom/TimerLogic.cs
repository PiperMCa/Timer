namespace Timer.Custom;

public class TimerLogic
{
    private int _intSec;
    private int _intMin;
    private int _intHrs;


    public TimerLogic()
    {
        Reset();
    }

    public void Reset()
    {
        _intSec = 0;
        _intMin = 0;
        _intHrs = 0;
    }
    
    public void SetTickCount()
    {
        _intSec++;
        if (_intSec == 60)
        {
            _intSec = 0;
            _intMin++;
        }
        if (_intMin == 60)
        {
            _intMin = 0;
            _intHrs++;
        }
    }

    public string GetFormattedString()
    {

        
        return _intHrs.ToString().PadLeft(totalWidth:2, paddingChar:'0') + ":" + _intMin.ToString().PadLeft(totalWidth:2, paddingChar:'0') + ":" + _intSec.ToString().PadLeft(totalWidth:2, paddingChar:'0');
    }
    
}

