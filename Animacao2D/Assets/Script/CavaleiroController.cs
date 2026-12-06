using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class CavaleiroController : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidadeAndar = 3f;
    public float velocidadeCorrer = 6f;
    public float forcaPulo = 8f;

    [Header("Idle2")]
    [Tooltip("Segundos parado até tocar o Idle2")]
    public float tempoParaIdle2 = 5f;

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    ContactFilter2D filtroChao;

    string estadoAtual;
    bool noChao;
    bool travado;   
    bool morto;
    float tempoParado;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        filtroChao.useNormalAngle = true;
        filtroChao.SetNormalAngle(45f, 135f);

        Tocar("Idle1");
    }

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null) return;

        noChao = rb.IsTouching(filtroChao) && rb.linearVelocity.y <= 0.1f;

        // Morto: só aceita R para reviver
        if (morto)
        {
            if (teclado.rKey.wasPressedThisFrame) Reviver();
            return;
        }

        if (teclado.kKey.wasPressedThisFrame) { Morrer(); return; }

        // Attack e Hit tocam até o fim, sem deixar andar
        if (travado)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (AnimacaoTerminou()) travado = false;
            else return;
        }

        if (teclado.hKey.wasPressedThisFrame) { TocarTravado("Hit"); return; }
        if (teclado.jKey.wasPressedThisFrame && noChao) { TocarTravado("Attack"); return; }

        // Movimento
        float direcao = 0f;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) direcao -= 1f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) direcao += 1f;
        bool correndo = teclado.leftShiftKey.isPressed;

        if (direcao != 0f) sr.flipX = direcao < 0f;   // vira para o lado que anda

        float velocidade = correndo ? velocidadeCorrer : velocidadeAndar;
        rb.linearVelocity = new Vector2(direcao * velocidade, rb.linearVelocity.y);

        // Pulo
        if (teclado.spaceKey.wasPressedThisFrame && noChao)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
            noChao = false;
        }

        // Escolhe a animação
        if (!noChao)
        {
            Tocar("Jump");
            tempoParado = 0f;
        }
        else if (direcao != 0f)
        {
            Tocar(correndo ? "Run" : "Walk");
            tempoParado = 0f;
        }
        else if (estadoAtual == "Idle2" && !AnimacaoTerminou())
        {
            // deixa o Idle2 terminar
        }
        else
        {
            tempoParado += Time.deltaTime;
            if (tempoParado >= tempoParaIdle2)
            {
                tempoParado = 0f;
                TocarDoInicio("Idle2");
            }
            else
            {
                Tocar("Idle1");
            }
        }
    }

    void Tocar(string estado)
    {
        if (estadoAtual == estado) return;
        TocarDoInicio(estado);
    }

    void TocarDoInicio(string estado)
    {
        anim.Play(estado, 0, 0f);
        estadoAtual = estado;
    }

    void TocarTravado(string estado)
    {
        travado = true;
        TocarDoInicio(estado);
    }

    bool AnimacaoTerminou()
    {
        var info = anim.GetCurrentAnimatorStateInfo(0);
        return info.IsName(estadoAtual) && info.normalizedTime >= 1f;
    }

    void Morrer()
    {
        morto = true;
        travado = false;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        TocarDoInicio("Dead");
    }

    void Reviver()
    {
        morto = false;
        tempoParado = 0f;
        TocarDoInicio("Idle1");
    }
}