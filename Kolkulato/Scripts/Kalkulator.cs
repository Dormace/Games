using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class Kalkulator : MonoBehaviour
{
    public Text textVvod;
    public Text textRavno;

    private float q = 0; // для хранения и вычисления цифр
    private string x = ""; // для +, -, *, /, %
    private string d; // для точки
    private bool p = true; // для +/-

    private string b = ""; // для склеивания цифр
    private float w = 0; // для хранения набранной цифры
    private float g = 0; // цифра для прибавления
    private float result = 0; // новая цифра
    private float old = 0; // старая цифра или уравнение

    private string ta, resultta; //параметр для записи цыфры и текста со стиранием
    private string na, resultna; //параметр для перевода цыфры и текста в строку
    private int count; // счётчик для точки

    private string bel; //сохранение текущей строки текста

    private float pminus = 0; //для цыфры с -

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    /*void Update()
    {
        
    }*/

    public void onClickNum(int num)
    {
        textVvod.text += num.ToString();
        bel = textVvod.text;
        g = num;
        if (x == "+")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + "," + g.ToString();
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old + result;
        }
        else if (x == "-")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + "," + g.ToString();
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old - result;
        }
        else if (x == "*")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + "," + g.ToString();
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old * result;
        }
        else if (x == "/")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + "," + g.ToString();
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old / result;
        }
        else if (x == "%")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + "," + g.ToString();
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old % result;
        }
        else
        {
            w = q;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + "," + g.ToString();
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                q = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                q = Convert.ToInt32(b);
            }
        }
    }

    public void onClickZnak(string znk)
    {
        textVvod.text += znk;
        bel = textVvod.text;
        x = znk;
        old = q;
        result = 0;
        d = "";
        p = true;
    }

    public void onClick0()
    {
        onClickNum(0);

        /*textVvod.text += "0";
        //q += 0;
        /*if (x == "+")
        {
            //q += 0;
            if (d == ".")
            {
                q += 0.0f;
                d = "";
            }
            else
            {
                q += 0;
            }
        }
        else if(x == "-")
        {
            //q -= 0;
            if (d == ".")
            {
                q -= 0.0f;
                d = "";
            }
            else
            {
                q -= 0;
            }
        }
        else if (x == "*")
        {
            //q *= 0;
            if (d == ".")
            {
                q *= 0.0f;
                d = "";
            }
            else
            {
                q *= 0;
            }
        }
        else if (x == "/")
        {
            //q /= 0;
            if (d == ".")
            {
                q /= 0.0f;
                d = "";
            }
            else
            {
                q /= 0;
            }
        }
        else if (x == "%")
        {
            //q %= 0;
            if (d == ".")
            {
                q %= 0.0f;
                d = "";
            }
            else
            {
                q %= 0;
            }
        }
        else
        {
            //q += 0;
            if (d == ".")
            {
                q += 0.0f;
                d = "";
            }
            else
            {
                q += 0;
            }
        }*/
        /*bel = textVvod.text;
        g = 0;
        if (x == "+")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + ",0";
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old + result;
        }
        else if (x == "-")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + ",0";
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old - result;
        }
        else if (x == "*")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + ",0";
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old * result;
        }
        else if (x == "/")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + ",0";
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old / result;
        }
        else if (x == "%")
        {
            w = result;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + ",0";
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                result = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }
            q = old % result;
        }
        else
        {
            w = q;
            if (d == ".")
            {
                if (count == 0)
                {
                    b = w.ToString() + ",0";
                    count = 1;
                }
                else
                {
                    b = w.ToString() + g.ToString();
                }
                q = float.Parse(b);
            }
            else
            {
                b = w.ToString() + g.ToString();
                q = Convert.ToInt32(b);
            }
        }*/
    }

    public void onClick1()
    {
        onClickNum(1);

        /*textVvod.text += "1";
        bel = textVvod.text;
        g = 1;
        if (x == "+")
        {
            w = result;
            /*if (d == ".")
            {
                g = 0.1f;
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
                d = "";
            }
            else
            {
                b = w.ToString() + g.ToString();
                result = Convert.ToInt32(b);
            }*/
        /*if (d == ".")
        {
            if (count == 0)
            {
                b = w.ToString() + ",1";
                count = 1;
            }
            else
            {
                b = w.ToString() + g.ToString();
            }
            result = float.Parse(b);
        }
        else
        {
            b = w.ToString() + g.ToString();
            result = Convert.ToInt32(b);
        }
        q = old + result;
    }
    else if (x == "-")
    {
        w = result;
        if (d == ".")
        {
            if (count == 0)
            {
                b = w.ToString() + ",1";
                count = 1;
            }
            else
            {
                b = w.ToString() + g.ToString();
            }
            result = float.Parse(b);
        }
        else
        {
            b = w.ToString() + g.ToString();
            result = Convert.ToInt32(b);
        }
        q = old - result;
    }
    else if (x == "*")
    {
        w = result;
        if (d == ".")
        {
            if (count == 0)
            {
                b = w.ToString() + ",1";
                count = 1;
            }
            else
            {
                b = w.ToString() + g.ToString();
            }
            result = float.Parse(b);
        }
        else
        {
            b = w.ToString() + g.ToString();
            result = Convert.ToInt32(b);
        }
        q = old * result;
    }
    else if (x == "/")
    {
        w = result;
        if (d == ".")
        {
            if (count == 0)
            {
                b = w.ToString() + ",1";
                count = 1;
            }
            else
            {
                b = w.ToString() + g.ToString();
            }
            result = float.Parse(b);
        }
        else
        {
            b = w.ToString() + g.ToString();
            result = Convert.ToInt32(b);
        }
        q = old / result;
    }
    else if (x == "%")
    {
        w = result;
        if (d == ".")
        {
            if (count == 0)
            {
                b = w.ToString() + ",1";
                count = 1;
            }
            else
            {
                b = w.ToString() + g.ToString();
            }
            result = float.Parse(b);
        }
        else
        {
            b = w.ToString() + g.ToString();
            result = Convert.ToInt32(b);
        }
        q = old % result;
    }
    else
    {
        w = q;
        if (d == ".")
        {
            if(count == 0)
            {
                b = w.ToString() + ",1";
                count = 1;
            }
            else
            {
                b = w.ToString() + g.ToString();
            }
            q = float.Parse(b);
            //q = float.TryParse(b);
            //d = "";
        }
        else
        {
            /*if (pminus == "-")
            {
                b = "-" + w.ToString() + g.ToString();
                pminus = "";
            }
            else
            {
                b = w.ToString() + g.ToString();
            }*/
        /*b = w.ToString() + g.ToString();
        q = Convert.ToInt32(b);
    }
}*/
    }

    public void onClick2()
    {
        onClickNum(2);
    }

    public void onClick3()
    {
        onClickNum(3);
    }

    public void onClick4()
    {
        onClickNum(4);
    }

    public void onClick5()
    {
        onClickNum(5);
    }

    public void onClick6()
    {
        onClickNum(6);
    }

    public void onClick7()
    {
        onClickNum(7);
    }

    public void onClick8()
    {
        onClickNum(8);
    }

    public void onClick9()
    {
        onClickNum(9);
    }

    public void onClickPlus()
    {
        onClickZnak("+");

        /*textVvod.text += "+";
        bel = textVvod.text;
        x = "+";
        old = q;
        result = 0;
        d = "";
        p = true;*/
    }

    public void onClickMinus()
    {
        onClickZnak("-");

        /*textVvod.text += "-";
        bel = textVvod.text;
        x = "-";
        old = q;
        result = 0;
        d = "";
        p = true;*/
    }

    public void onClickYmnog()
    {
        onClickZnak("*");

        /*textVvod.text += "*";
        bel = textVvod.text;
        x = "*";
        old = q;
        result = 0;
        d = "";
        p = true;*/
    }

    public void onClickDel()
    {
        onClickZnak("/");

        /*textVvod.text += "/";
        bel = textVvod.text;
        x = "/";
        old = q;
        result = 0;
        d = "";
        p = true;*/
    }

    public void onClickProcent()
    {
        onClickZnak("%");

        /*textVvod.text += "%";
        bel = textVvod.text;
        x = "%";
        old = q;
        result = 0;
        d = "";
        p = true;*/
    }

    public void onClickTochka()
    {
        textVvod.text += ".";
        bel = textVvod.text;
        d = ".";
        count = 0;
    }

    public void onClickPlusOrMinus()
    {
        if (p == true)
        {
            textVvod.text = bel + "-";
            //pminus = "-";
            if (x != "")
            {
                //pminus = result;
                //result = Math.Abs(result);
                result *= -1;
                //Debug.Log(result);
                if (x == "+")
                {
                    x = "-";
                    q = old + result;
                    //q = old - (result * -1);
                }
                else if (x == "-")
                {
                    x = "+";
                    q = old - result ;
                }
                else if (x == "*") q = old * result;
                else if (x == "/") q = old / result;
                else if (x == "%") q = old % result;
                /*else
                {
                    q *= -1;
                }*/
            }
            else
            {
                //pminus = old;
                //q = Math.Abs(q);
                q *= -1;
                //Debug.Log(q);
            }
            p = false;
        }
        else
        {
            textVvod.text = bel + "";
            //pminus = "";
            if (x != "")
            {
                //result = Math.Abs(result);
                result *= -1;
                //Debug.Log(result);
            }
            else
            {
                //q = Math.Abs(q);
                q *= -1;
                //Debug.Log(q);
            }
            p = true;
        }
    }

    public void onClickRavno()
    {
        textRavno.text = old.ToString() + x + result.ToString() + " = " + q.ToString();//"= " + q.ToString() + " ; " + old.ToString() + x + result.ToString();
    }

    public void onClickC()
    {
        textVvod.text = "";
        textRavno.text = "=";
        q = 0;
        old = 0;
        result = 0;
        x = "";
        d = "";

        b = "";
        w = 0;
        g = 0;

        ta = "";
        na = "";
        count = 1;

        bel = "";
        p = true;
    }

    public void onClickCe()
    {
        na = textVvod.text;
        //ta = na.Substring(0, na.Length - 1);
        ta = na.Remove(na.Length - 1);
        textVvod.text = ta;

        /*if (x == "+")
        {
            na = old.ToString() + " + " + result.ToString(); 
        }
        else if(x == "-")
        {
            na = old.ToString() + "-" + result.ToString();
        }
        else if (x == "*")
        {
            na = old.ToString() + "*" + result.ToString();
        }
        else if (x == "/")
        {
            na = old.ToString() + "/" + result.ToString();
        }
        else if (x == "%")
        {
            na = old.ToString() + "%" + result.ToString();
        }
        else
        {
            na = q.ToString();
        }
        ta = na.Remove(na.Length - 1);
        q = float.Parse(ta);
        if (result == 0)
        {
            resultna = x;
            resultta = resultna.Remove(na.Length - 1);
            x = resultta;
        }
        else if (x == "")
        {
            resultna = old.ToString();
            resultta = resultna.Remove(na.Length - 1);
            old = float.Parse(resultta);
        }
        else
        {
            resultna = result.ToString();
            resultta = resultna.Remove(na.Length - 1);
            result = float.Parse(resultta);
        }*/
        
        if(result == 0)
        {
            //Debug.Log(q);
            if (x == "")
            {
                //Debug.Log(q);
                resultna = q.ToString();
                resultta = resultna.Remove(resultna.Length - 1);
                if(resultta.Length == 0) q = 0;
                else q = float.Parse(resultta);
                //Debug.Log(q);
            }
            else
            {
                //Debug.Log(q);
                na = old.ToString() + x;
                ta = na.Remove(na.Length - 1);
                q = float.Parse(ta);
                resultna = x;
                resultta = resultna.Remove(resultna.Length - 1);
                x = resultta;
                //Debug.Log(x);
                //Debug.Log(q);
            }
        }
        else
        {
            resultna = result.ToString();
            resultta = resultna.Remove(resultna.Length - 1);
            //result = float.Parse(resultta);
            if (resultta.Length == 0) result = 0;
            else result = float.Parse(resultta);

            if (x == "+")
            {
                q = old + result;
            }
            else if (x == "-")
            {
                q = old - result;
            }
            else if (x == "*")
            {
                q = old * result;
            }
            else if (x == "/")
            {
                q = old / result;
            }
            else if (x == "%")
            {
                q = old % result;
            }
            else
            {
                q = old;
            }
        }
    }

    public void onClickCoren()
    {
        textVvod.text = "coren " + textVvod.text;
        q = Mathf.Sqrt(q);
        textRavno.text = q.ToString();
    }

    public void onClickSin()
    {
        textVvod.text = "sin " + textVvod.text;
        q = Mathf.Sin(q);
        textRavno.text = q.ToString();
    }

    public void onClickCos()
    {
        textVvod.text = "cos " + textVvod.text;
        q = Mathf.Cos(q);
        textRavno.text = q.ToString();
    }

    public void onClickPi()
    {
        textVvod.text += "pi";
        bel = textVvod.text;
        if (x == "+")
        {
            q += Mathf.PI;
        }
        else if (x == "-")
        {
            q -= Mathf.PI;
        }
        else if (x == "*")
        {
            q *= Mathf.PI;
        }
        else if (x == "/")
        {
            q /= Mathf.PI;
        }
        else if (x == "%")
        {
            q %= Mathf.PI;
        }
        else
        {
            q += Mathf.PI;
        }
    }
}
