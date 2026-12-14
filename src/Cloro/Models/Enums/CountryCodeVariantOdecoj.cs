using System;
using System.Text.Json.Serialization;
using Cloro.Core.Enum;

namespace Cloro.Models.Enums;

/// <summary>
/// ISO 3166-1 alpha-2 country code for localized search results. See <see href="/api-reference/endpoint/countries">List of countries</see> for the codes each provider supports. Required in the standard request shape unless you send <c>gl</c>. When you supply 'url' instead, country is derived from the URL's 'gl' — pass it explicitly to override that, or when the URL has no 'gl'.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CountryCodeVariantOdecoj>))]
public sealed class CountryCodeVariantOdecoj : OpenStringEnum<CountryCodeVariantOdecoj>
{
    private CountryCodeVariantOdecoj(string value) : base(value)
    {
    }

    public static readonly CountryCodeVariantOdecoj Ad = new("AD");

    public static readonly CountryCodeVariantOdecoj Ae = new("AE");

    public static readonly CountryCodeVariantOdecoj Af = new("AF");

    public static readonly CountryCodeVariantOdecoj Ag = new("AG");

    public static readonly CountryCodeVariantOdecoj Ai = new("AI");

    public static readonly CountryCodeVariantOdecoj Al = new("AL");

    public static readonly CountryCodeVariantOdecoj Am = new("AM");

    public static readonly CountryCodeVariantOdecoj Ao = new("AO");

    public static readonly CountryCodeVariantOdecoj Aq = new("AQ");

    public static readonly CountryCodeVariantOdecoj Ar = new("AR");

    public static readonly CountryCodeVariantOdecoj As = new("AS");

    public static readonly CountryCodeVariantOdecoj At = new("AT");

    public static readonly CountryCodeVariantOdecoj Au = new("AU");

    public static readonly CountryCodeVariantOdecoj Aw = new("AW");

    public static readonly CountryCodeVariantOdecoj Ax = new("AX");

    public static readonly CountryCodeVariantOdecoj Az = new("AZ");

    public static readonly CountryCodeVariantOdecoj Ba = new("BA");

    public static readonly CountryCodeVariantOdecoj Bb = new("BB");

    public static readonly CountryCodeVariantOdecoj Bd = new("BD");

    public static readonly CountryCodeVariantOdecoj Be = new("BE");

    public static readonly CountryCodeVariantOdecoj Bf = new("BF");

    public static readonly CountryCodeVariantOdecoj Bg = new("BG");

    public static readonly CountryCodeVariantOdecoj Bh = new("BH");

    public static readonly CountryCodeVariantOdecoj Bi = new("BI");

    public static readonly CountryCodeVariantOdecoj Bj = new("BJ");

    public static readonly CountryCodeVariantOdecoj Bl = new("BL");

    public static readonly CountryCodeVariantOdecoj Bm = new("BM");

    public static readonly CountryCodeVariantOdecoj Bn = new("BN");

    public static readonly CountryCodeVariantOdecoj Bo = new("BO");

    public static readonly CountryCodeVariantOdecoj Bq = new("BQ");

    public static readonly CountryCodeVariantOdecoj Br = new("BR");

    public static readonly CountryCodeVariantOdecoj Bs = new("BS");

    public static readonly CountryCodeVariantOdecoj Bt = new("BT");

    public static readonly CountryCodeVariantOdecoj Bv = new("BV");

    public static readonly CountryCodeVariantOdecoj Bw = new("BW");

    public static readonly CountryCodeVariantOdecoj By = new("BY");

    public static readonly CountryCodeVariantOdecoj Bz = new("BZ");

    public static readonly CountryCodeVariantOdecoj Ca = new("CA");

    public static readonly CountryCodeVariantOdecoj Cc = new("CC");

    public static readonly CountryCodeVariantOdecoj Cd = new("CD");

    public static readonly CountryCodeVariantOdecoj Cf = new("CF");

    public static readonly CountryCodeVariantOdecoj Cg = new("CG");

    public static readonly CountryCodeVariantOdecoj Ch = new("CH");

    public static readonly CountryCodeVariantOdecoj Ci = new("CI");

    public static readonly CountryCodeVariantOdecoj Ck = new("CK");

    public static readonly CountryCodeVariantOdecoj Cl = new("CL");

    public static readonly CountryCodeVariantOdecoj Cm = new("CM");

    public static readonly CountryCodeVariantOdecoj Cn = new("CN");

    public static readonly CountryCodeVariantOdecoj Co = new("CO");

    public static readonly CountryCodeVariantOdecoj Cr = new("CR");

    public static readonly CountryCodeVariantOdecoj Cu = new("CU");

    public static readonly CountryCodeVariantOdecoj Cv = new("CV");

    public static readonly CountryCodeVariantOdecoj Cw = new("CW");

    public static readonly CountryCodeVariantOdecoj Cx = new("CX");

    public static readonly CountryCodeVariantOdecoj Cy = new("CY");

    public static readonly CountryCodeVariantOdecoj Cz = new("CZ");

    public static readonly CountryCodeVariantOdecoj De = new("DE");

    public static readonly CountryCodeVariantOdecoj Dj = new("DJ");

    public static readonly CountryCodeVariantOdecoj Dk = new("DK");

    public static readonly CountryCodeVariantOdecoj Dm = new("DM");

    public static readonly CountryCodeVariantOdecoj Do = new("DO");

    public static readonly CountryCodeVariantOdecoj Dz = new("DZ");

    public static readonly CountryCodeVariantOdecoj Ec = new("EC");

    public static readonly CountryCodeVariantOdecoj Ee = new("EE");

    public static readonly CountryCodeVariantOdecoj Eg = new("EG");

    public static readonly CountryCodeVariantOdecoj Eh = new("EH");

    public static readonly CountryCodeVariantOdecoj Er = new("ER");

    public static readonly CountryCodeVariantOdecoj Es = new("ES");

    public static readonly CountryCodeVariantOdecoj Et = new("ET");

    public static readonly CountryCodeVariantOdecoj Fi = new("FI");

    public static readonly CountryCodeVariantOdecoj Fj = new("FJ");

    public static readonly CountryCodeVariantOdecoj Fk = new("FK");

    public static readonly CountryCodeVariantOdecoj Fm = new("FM");

    public static readonly CountryCodeVariantOdecoj Fo = new("FO");

    public static readonly CountryCodeVariantOdecoj Fr = new("FR");

    public static readonly CountryCodeVariantOdecoj Ga = new("GA");

    public static readonly CountryCodeVariantOdecoj Gb = new("GB");

    public static readonly CountryCodeVariantOdecoj Gd = new("GD");

    public static readonly CountryCodeVariantOdecoj Ge = new("GE");

    public static readonly CountryCodeVariantOdecoj Gf = new("GF");

    public static readonly CountryCodeVariantOdecoj Gg = new("GG");

    public static readonly CountryCodeVariantOdecoj Gh = new("GH");

    public static readonly CountryCodeVariantOdecoj Gi = new("GI");

    public static readonly CountryCodeVariantOdecoj Gl = new("GL");

    public static readonly CountryCodeVariantOdecoj Gm = new("GM");

    public static readonly CountryCodeVariantOdecoj Gn = new("GN");

    public static readonly CountryCodeVariantOdecoj Gp = new("GP");

    public static readonly CountryCodeVariantOdecoj Gq = new("GQ");

    public static readonly CountryCodeVariantOdecoj Gr = new("GR");

    public static readonly CountryCodeVariantOdecoj Gs = new("GS");

    public static readonly CountryCodeVariantOdecoj Gt = new("GT");

    public static readonly CountryCodeVariantOdecoj Gu = new("GU");

    public static readonly CountryCodeVariantOdecoj Gw = new("GW");

    public static readonly CountryCodeVariantOdecoj Gy = new("GY");

    public static readonly CountryCodeVariantOdecoj Hk = new("HK");

    public static readonly CountryCodeVariantOdecoj Hm = new("HM");

    public static readonly CountryCodeVariantOdecoj Hn = new("HN");

    public static readonly CountryCodeVariantOdecoj Hr = new("HR");

    public static readonly CountryCodeVariantOdecoj Ht = new("HT");

    public static readonly CountryCodeVariantOdecoj Hu = new("HU");

    public static readonly CountryCodeVariantOdecoj Id = new("ID");

    public static readonly CountryCodeVariantOdecoj Ie = new("IE");

    public static readonly CountryCodeVariantOdecoj Il = new("IL");

    public static readonly CountryCodeVariantOdecoj Im = new("IM");

    public static readonly CountryCodeVariantOdecoj In = new("IN");

    public static readonly CountryCodeVariantOdecoj Io = new("IO");

    public static readonly CountryCodeVariantOdecoj Iq = new("IQ");

    public static readonly CountryCodeVariantOdecoj Ir = new("IR");

    public static readonly CountryCodeVariantOdecoj IsMember = new("IS");

    public static readonly CountryCodeVariantOdecoj It = new("IT");

    public static readonly CountryCodeVariantOdecoj Je = new("JE");

    public static readonly CountryCodeVariantOdecoj Jm = new("JM");

    public static readonly CountryCodeVariantOdecoj Jo = new("JO");

    public static readonly CountryCodeVariantOdecoj Jp = new("JP");

    public static readonly CountryCodeVariantOdecoj Ke = new("KE");

    public static readonly CountryCodeVariantOdecoj Kg = new("KG");

    public static readonly CountryCodeVariantOdecoj Kh = new("KH");

    public static readonly CountryCodeVariantOdecoj Ki = new("KI");

    public static readonly CountryCodeVariantOdecoj Km = new("KM");

    public static readonly CountryCodeVariantOdecoj Kn = new("KN");

    public static readonly CountryCodeVariantOdecoj Kp = new("KP");

    public static readonly CountryCodeVariantOdecoj Kr = new("KR");

    public static readonly CountryCodeVariantOdecoj Kw = new("KW");

    public static readonly CountryCodeVariantOdecoj Ky = new("KY");

    public static readonly CountryCodeVariantOdecoj Kz = new("KZ");

    public static readonly CountryCodeVariantOdecoj La = new("LA");

    public static readonly CountryCodeVariantOdecoj Lb = new("LB");

    public static readonly CountryCodeVariantOdecoj Lc = new("LC");

    public static readonly CountryCodeVariantOdecoj Li = new("LI");

    public static readonly CountryCodeVariantOdecoj Lk = new("LK");

    public static readonly CountryCodeVariantOdecoj Lr = new("LR");

    public static readonly CountryCodeVariantOdecoj Ls = new("LS");

    public static readonly CountryCodeVariantOdecoj Lt = new("LT");

    public static readonly CountryCodeVariantOdecoj Lu = new("LU");

    public static readonly CountryCodeVariantOdecoj Lv = new("LV");

    public static readonly CountryCodeVariantOdecoj Ly = new("LY");

    public static readonly CountryCodeVariantOdecoj Ma = new("MA");

    public static readonly CountryCodeVariantOdecoj Mc = new("MC");

    public static readonly CountryCodeVariantOdecoj Md = new("MD");

    public static readonly CountryCodeVariantOdecoj Me = new("ME");

    public static readonly CountryCodeVariantOdecoj Mf = new("MF");

    public static readonly CountryCodeVariantOdecoj Mg = new("MG");

    public static readonly CountryCodeVariantOdecoj Mh = new("MH");

    public static readonly CountryCodeVariantOdecoj Mk = new("MK");

    public static readonly CountryCodeVariantOdecoj Ml = new("ML");

    public static readonly CountryCodeVariantOdecoj Mm = new("MM");

    public static readonly CountryCodeVariantOdecoj Mn = new("MN");

    public static readonly CountryCodeVariantOdecoj Mo = new("MO");

    public static readonly CountryCodeVariantOdecoj Mp = new("MP");

    public static readonly CountryCodeVariantOdecoj Mq = new("MQ");

    public static readonly CountryCodeVariantOdecoj Mr = new("MR");

    public static readonly CountryCodeVariantOdecoj Ms = new("MS");

    public static readonly CountryCodeVariantOdecoj Mt = new("MT");

    public static readonly CountryCodeVariantOdecoj Mu = new("MU");

    public static readonly CountryCodeVariantOdecoj Mv = new("MV");

    public static readonly CountryCodeVariantOdecoj Mw = new("MW");

    public static readonly CountryCodeVariantOdecoj Mx = new("MX");

    public static readonly CountryCodeVariantOdecoj My = new("MY");

    public static readonly CountryCodeVariantOdecoj Mz = new("MZ");

    public static readonly CountryCodeVariantOdecoj Na = new("NA");

    public static readonly CountryCodeVariantOdecoj Nc = new("NC");

    public static readonly CountryCodeVariantOdecoj Ne = new("NE");

    public static readonly CountryCodeVariantOdecoj Nf = new("NF");

    public static readonly CountryCodeVariantOdecoj Ng = new("NG");

    public static readonly CountryCodeVariantOdecoj Ni = new("NI");

    public static readonly CountryCodeVariantOdecoj Nl = new("NL");

    public static readonly CountryCodeVariantOdecoj No = new("NO");

    public static readonly CountryCodeVariantOdecoj Np = new("NP");

    public static readonly CountryCodeVariantOdecoj Nr = new("NR");

    public static readonly CountryCodeVariantOdecoj Nu = new("NU");

    public static readonly CountryCodeVariantOdecoj Nz = new("NZ");

    public static readonly CountryCodeVariantOdecoj Om = new("OM");

    public static readonly CountryCodeVariantOdecoj Pa = new("PA");

    public static readonly CountryCodeVariantOdecoj Pe = new("PE");

    public static readonly CountryCodeVariantOdecoj Pf = new("PF");

    public static readonly CountryCodeVariantOdecoj Pg = new("PG");

    public static readonly CountryCodeVariantOdecoj Ph = new("PH");

    public static readonly CountryCodeVariantOdecoj Pk = new("PK");

    public static readonly CountryCodeVariantOdecoj Pl = new("PL");

    public static readonly CountryCodeVariantOdecoj Pm = new("PM");

    public static readonly CountryCodeVariantOdecoj Pn = new("PN");

    public static readonly CountryCodeVariantOdecoj Pr = new("PR");

    public static readonly CountryCodeVariantOdecoj Ps = new("PS");

    public static readonly CountryCodeVariantOdecoj Pt = new("PT");

    public static readonly CountryCodeVariantOdecoj Pw = new("PW");

    public static readonly CountryCodeVariantOdecoj Py = new("PY");

    public static readonly CountryCodeVariantOdecoj Qa = new("QA");

    public static readonly CountryCodeVariantOdecoj Re = new("RE");

    public static readonly CountryCodeVariantOdecoj Ro = new("RO");

    public static readonly CountryCodeVariantOdecoj Rs = new("RS");

    public static readonly CountryCodeVariantOdecoj Ru = new("RU");

    public static readonly CountryCodeVariantOdecoj Rw = new("RW");

    public static readonly CountryCodeVariantOdecoj Sa = new("SA");

    public static readonly CountryCodeVariantOdecoj Sb = new("SB");

    public static readonly CountryCodeVariantOdecoj Sc = new("SC");

    public static readonly CountryCodeVariantOdecoj Sd = new("SD");

    public static readonly CountryCodeVariantOdecoj Se = new("SE");

    public static readonly CountryCodeVariantOdecoj Sg = new("SG");

    public static readonly CountryCodeVariantOdecoj Sh = new("SH");

    public static readonly CountryCodeVariantOdecoj Si = new("SI");

    public static readonly CountryCodeVariantOdecoj Sj = new("SJ");

    public static readonly CountryCodeVariantOdecoj Sk = new("SK");

    public static readonly CountryCodeVariantOdecoj Sl = new("SL");

    public static readonly CountryCodeVariantOdecoj Sm = new("SM");

    public static readonly CountryCodeVariantOdecoj Sn = new("SN");

    public static readonly CountryCodeVariantOdecoj So = new("SO");

    public static readonly CountryCodeVariantOdecoj Sr = new("SR");

    public static readonly CountryCodeVariantOdecoj Ss = new("SS");

    public static readonly CountryCodeVariantOdecoj St = new("ST");

    public static readonly CountryCodeVariantOdecoj Sv = new("SV");

    public static readonly CountryCodeVariantOdecoj Sx = new("SX");

    public static readonly CountryCodeVariantOdecoj Sy = new("SY");

    public static readonly CountryCodeVariantOdecoj Sz = new("SZ");

    public static readonly CountryCodeVariantOdecoj Tc = new("TC");

    public static readonly CountryCodeVariantOdecoj Td = new("TD");

    public static readonly CountryCodeVariantOdecoj Tf = new("TF");

    public static readonly CountryCodeVariantOdecoj Tg = new("TG");

    public static readonly CountryCodeVariantOdecoj Th = new("TH");

    public static readonly CountryCodeVariantOdecoj Tj = new("TJ");

    public static readonly CountryCodeVariantOdecoj Tk = new("TK");

    public static readonly CountryCodeVariantOdecoj Tl = new("TL");

    public static readonly CountryCodeVariantOdecoj Tm = new("TM");

    public static readonly CountryCodeVariantOdecoj Tn = new("TN");

    public static readonly CountryCodeVariantOdecoj To = new("TO");

    public static readonly CountryCodeVariantOdecoj Tr = new("TR");

    public static readonly CountryCodeVariantOdecoj Tt = new("TT");

    public static readonly CountryCodeVariantOdecoj Tv = new("TV");

    public static readonly CountryCodeVariantOdecoj Tw = new("TW");

    public static readonly CountryCodeVariantOdecoj Tz = new("TZ");

    public static readonly CountryCodeVariantOdecoj Ua = new("UA");

    public static readonly CountryCodeVariantOdecoj Ug = new("UG");

    public static readonly CountryCodeVariantOdecoj Um = new("UM");

    public static readonly CountryCodeVariantOdecoj Us = new("US");

    public static readonly CountryCodeVariantOdecoj Uy = new("UY");

    public static readonly CountryCodeVariantOdecoj Uz = new("UZ");

    public static readonly CountryCodeVariantOdecoj Va = new("VA");

    public static readonly CountryCodeVariantOdecoj Vc = new("VC");

    public static readonly CountryCodeVariantOdecoj Ve = new("VE");

    public static readonly CountryCodeVariantOdecoj Vg = new("VG");

    public static readonly CountryCodeVariantOdecoj Vi = new("VI");

    public static readonly CountryCodeVariantOdecoj Vn = new("VN");

    public static readonly CountryCodeVariantOdecoj Vu = new("VU");

    public static readonly CountryCodeVariantOdecoj Wf = new("WF");

    public static readonly CountryCodeVariantOdecoj Ws = new("WS");

    public static readonly CountryCodeVariantOdecoj Xk = new("XK");

    public static readonly CountryCodeVariantOdecoj Ye = new("YE");

    public static readonly CountryCodeVariantOdecoj Yt = new("YT");

    public static readonly CountryCodeVariantOdecoj Za = new("ZA");

    public static readonly CountryCodeVariantOdecoj Zm = new("ZM");

    public static readonly CountryCodeVariantOdecoj Zw = new("ZW");

    public TResult Match<TResult>(Func<TResult> onAd,
        Func<TResult> onAe,
        Func<TResult> onAf,
        Func<TResult> onAg,
        Func<TResult> onAi,
        Func<TResult> onAl,
        Func<TResult> onAm,
        Func<TResult> onAo,
        Func<TResult> onAq,
        Func<TResult> onAr,
        Func<TResult> onAs,
        Func<TResult> onAt,
        Func<TResult> onAu,
        Func<TResult> onAw,
        Func<TResult> onAx,
        Func<TResult> onAz,
        Func<TResult> onBa,
        Func<TResult> onBb,
        Func<TResult> onBd,
        Func<TResult> onBe,
        Func<TResult> onBf,
        Func<TResult> onBg,
        Func<TResult> onBh,
        Func<TResult> onBi,
        Func<TResult> onBj,
        Func<TResult> onBl,
        Func<TResult> onBm,
        Func<TResult> onBn,
        Func<TResult> onBo,
        Func<TResult> onBq,
        Func<TResult> onBr,
        Func<TResult> onBs,
        Func<TResult> onBt,
        Func<TResult> onBv,
        Func<TResult> onBw,
        Func<TResult> onBy,
        Func<TResult> onBz,
        Func<TResult> onCa,
        Func<TResult> onCc,
        Func<TResult> onCd,
        Func<TResult> onCf,
        Func<TResult> onCg,
        Func<TResult> onCh,
        Func<TResult> onCi,
        Func<TResult> onCk,
        Func<TResult> onCl,
        Func<TResult> onCm,
        Func<TResult> onCn,
        Func<TResult> onCo,
        Func<TResult> onCr,
        Func<TResult> onCu,
        Func<TResult> onCv,
        Func<TResult> onCw,
        Func<TResult> onCx,
        Func<TResult> onCy,
        Func<TResult> onCz,
        Func<TResult> onDe,
        Func<TResult> onDj,
        Func<TResult> onDk,
        Func<TResult> onDm,
        Func<TResult> onDo,
        Func<TResult> onDz,
        Func<TResult> onEc,
        Func<TResult> onEe,
        Func<TResult> onEg,
        Func<TResult> onEh,
        Func<TResult> onEr,
        Func<TResult> onEs,
        Func<TResult> onEt,
        Func<TResult> onFi,
        Func<TResult> onFj,
        Func<TResult> onFk,
        Func<TResult> onFm,
        Func<TResult> onFo,
        Func<TResult> onFr,
        Func<TResult> onGa,
        Func<TResult> onGb,
        Func<TResult> onGd,
        Func<TResult> onGe,
        Func<TResult> onGf,
        Func<TResult> onGg,
        Func<TResult> onGh,
        Func<TResult> onGi,
        Func<TResult> onGl,
        Func<TResult> onGm,
        Func<TResult> onGn,
        Func<TResult> onGp,
        Func<TResult> onGq,
        Func<TResult> onGr,
        Func<TResult> onGs,
        Func<TResult> onGt,
        Func<TResult> onGu,
        Func<TResult> onGw,
        Func<TResult> onGy,
        Func<TResult> onHk,
        Func<TResult> onHm,
        Func<TResult> onHn,
        Func<TResult> onHr,
        Func<TResult> onHt,
        Func<TResult> onHu,
        Func<TResult> onId,
        Func<TResult> onIe,
        Func<TResult> onIl,
        Func<TResult> onIm,
        Func<TResult> onIn,
        Func<TResult> onIo,
        Func<TResult> onIq,
        Func<TResult> onIr,
        Func<TResult> onIsMember,
        Func<TResult> onIt,
        Func<TResult> onJe,
        Func<TResult> onJm,
        Func<TResult> onJo,
        Func<TResult> onJp,
        Func<TResult> onKe,
        Func<TResult> onKg,
        Func<TResult> onKh,
        Func<TResult> onKi,
        Func<TResult> onKm,
        Func<TResult> onKn,
        Func<TResult> onKp,
        Func<TResult> onKr,
        Func<TResult> onKw,
        Func<TResult> onKy,
        Func<TResult> onKz,
        Func<TResult> onLa,
        Func<TResult> onLb,
        Func<TResult> onLc,
        Func<TResult> onLi,
        Func<TResult> onLk,
        Func<TResult> onLr,
        Func<TResult> onLs,
        Func<TResult> onLt,
        Func<TResult> onLu,
        Func<TResult> onLv,
        Func<TResult> onLy,
        Func<TResult> onMa,
        Func<TResult> onMc,
        Func<TResult> onMd,
        Func<TResult> onMe,
        Func<TResult> onMf,
        Func<TResult> onMg,
        Func<TResult> onMh,
        Func<TResult> onMk,
        Func<TResult> onMl,
        Func<TResult> onMm,
        Func<TResult> onMn,
        Func<TResult> onMo,
        Func<TResult> onMp,
        Func<TResult> onMq,
        Func<TResult> onMr,
        Func<TResult> onMs,
        Func<TResult> onMt,
        Func<TResult> onMu,
        Func<TResult> onMv,
        Func<TResult> onMw,
        Func<TResult> onMx,
        Func<TResult> onMy,
        Func<TResult> onMz,
        Func<TResult> onNa,
        Func<TResult> onNc,
        Func<TResult> onNe,
        Func<TResult> onNf,
        Func<TResult> onNg,
        Func<TResult> onNi,
        Func<TResult> onNl,
        Func<TResult> onNo,
        Func<TResult> onNp,
        Func<TResult> onNr,
        Func<TResult> onNu,
        Func<TResult> onNz,
        Func<TResult> onOm,
        Func<TResult> onPa,
        Func<TResult> onPe,
        Func<TResult> onPf,
        Func<TResult> onPg,
        Func<TResult> onPh,
        Func<TResult> onPk,
        Func<TResult> onPl,
        Func<TResult> onPm,
        Func<TResult> onPn,
        Func<TResult> onPr,
        Func<TResult> onPs,
        Func<TResult> onPt,
        Func<TResult> onPw,
        Func<TResult> onPy,
        Func<TResult> onQa,
        Func<TResult> onRe,
        Func<TResult> onRo,
        Func<TResult> onRs,
        Func<TResult> onRu,
        Func<TResult> onRw,
        Func<TResult> onSa,
        Func<TResult> onSb,
        Func<TResult> onSc,
        Func<TResult> onSd,
        Func<TResult> onSe,
        Func<TResult> onSg,
        Func<TResult> onSh,
        Func<TResult> onSi,
        Func<TResult> onSj,
        Func<TResult> onSk,
        Func<TResult> onSl,
        Func<TResult> onSm,
        Func<TResult> onSn,
        Func<TResult> onSo,
        Func<TResult> onSr,
        Func<TResult> onSs,
        Func<TResult> onSt,
        Func<TResult> onSv,
        Func<TResult> onSx,
        Func<TResult> onSy,
        Func<TResult> onSz,
        Func<TResult> onTc,
        Func<TResult> onTd,
        Func<TResult> onTf,
        Func<TResult> onTg,
        Func<TResult> onTh,
        Func<TResult> onTj,
        Func<TResult> onTk,
        Func<TResult> onTl,
        Func<TResult> onTm,
        Func<TResult> onTn,
        Func<TResult> onTo,
        Func<TResult> onTr,
        Func<TResult> onTt,
        Func<TResult> onTv,
        Func<TResult> onTw,
        Func<TResult> onTz,
        Func<TResult> onUa,
        Func<TResult> onUg,
        Func<TResult> onUm,
        Func<TResult> onUs,
        Func<TResult> onUy,
        Func<TResult> onUz,
        Func<TResult> onVa,
        Func<TResult> onVc,
        Func<TResult> onVe,
        Func<TResult> onVg,
        Func<TResult> onVi,
        Func<TResult> onVn,
        Func<TResult> onVu,
        Func<TResult> onWf,
        Func<TResult> onWs,
        Func<TResult> onXk,
        Func<TResult> onYe,
        Func<TResult> onYt,
        Func<TResult> onZa,
        Func<TResult> onZm,
        Func<TResult> onZw,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ad => onAd(),
            _ when this == Ae => onAe(),
            _ when this == Af => onAf(),
            _ when this == Ag => onAg(),
            _ when this == Ai => onAi(),
            _ when this == Al => onAl(),
            _ when this == Am => onAm(),
            _ when this == Ao => onAo(),
            _ when this == Aq => onAq(),
            _ when this == Ar => onAr(),
            _ when this == As => onAs(),
            _ when this == At => onAt(),
            _ when this == Au => onAu(),
            _ when this == Aw => onAw(),
            _ when this == Ax => onAx(),
            _ when this == Az => onAz(),
            _ when this == Ba => onBa(),
            _ when this == Bb => onBb(),
            _ when this == Bd => onBd(),
            _ when this == Be => onBe(),
            _ when this == Bf => onBf(),
            _ when this == Bg => onBg(),
            _ when this == Bh => onBh(),
            _ when this == Bi => onBi(),
            _ when this == Bj => onBj(),
            _ when this == Bl => onBl(),
            _ when this == Bm => onBm(),
            _ when this == Bn => onBn(),
            _ when this == Bo => onBo(),
            _ when this == Bq => onBq(),
            _ when this == Br => onBr(),
            _ when this == Bs => onBs(),
            _ when this == Bt => onBt(),
            _ when this == Bv => onBv(),
            _ when this == Bw => onBw(),
            _ when this == By => onBy(),
            _ when this == Bz => onBz(),
            _ when this == Ca => onCa(),
            _ when this == Cc => onCc(),
            _ when this == Cd => onCd(),
            _ when this == Cf => onCf(),
            _ when this == Cg => onCg(),
            _ when this == Ch => onCh(),
            _ when this == Ci => onCi(),
            _ when this == Ck => onCk(),
            _ when this == Cl => onCl(),
            _ when this == Cm => onCm(),
            _ when this == Cn => onCn(),
            _ when this == Co => onCo(),
            _ when this == Cr => onCr(),
            _ when this == Cu => onCu(),
            _ when this == Cv => onCv(),
            _ when this == Cw => onCw(),
            _ when this == Cx => onCx(),
            _ when this == Cy => onCy(),
            _ when this == Cz => onCz(),
            _ when this == De => onDe(),
            _ when this == Dj => onDj(),
            _ when this == Dk => onDk(),
            _ when this == Dm => onDm(),
            _ when this == Do => onDo(),
            _ when this == Dz => onDz(),
            _ when this == Ec => onEc(),
            _ when this == Ee => onEe(),
            _ when this == Eg => onEg(),
            _ when this == Eh => onEh(),
            _ when this == Er => onEr(),
            _ when this == Es => onEs(),
            _ when this == Et => onEt(),
            _ when this == Fi => onFi(),
            _ when this == Fj => onFj(),
            _ when this == Fk => onFk(),
            _ when this == Fm => onFm(),
            _ when this == Fo => onFo(),
            _ when this == Fr => onFr(),
            _ when this == Ga => onGa(),
            _ when this == Gb => onGb(),
            _ when this == Gd => onGd(),
            _ when this == Ge => onGe(),
            _ when this == Gf => onGf(),
            _ when this == Gg => onGg(),
            _ when this == Gh => onGh(),
            _ when this == Gi => onGi(),
            _ when this == Gl => onGl(),
            _ when this == Gm => onGm(),
            _ when this == Gn => onGn(),
            _ when this == Gp => onGp(),
            _ when this == Gq => onGq(),
            _ when this == Gr => onGr(),
            _ when this == Gs => onGs(),
            _ when this == Gt => onGt(),
            _ when this == Gu => onGu(),
            _ when this == Gw => onGw(),
            _ when this == Gy => onGy(),
            _ when this == Hk => onHk(),
            _ when this == Hm => onHm(),
            _ when this == Hn => onHn(),
            _ when this == Hr => onHr(),
            _ when this == Ht => onHt(),
            _ when this == Hu => onHu(),
            _ when this == Id => onId(),
            _ when this == Ie => onIe(),
            _ when this == Il => onIl(),
            _ when this == Im => onIm(),
            _ when this == In => onIn(),
            _ when this == Io => onIo(),
            _ when this == Iq => onIq(),
            _ when this == Ir => onIr(),
            _ when this == IsMember => onIsMember(),
            _ when this == It => onIt(),
            _ when this == Je => onJe(),
            _ when this == Jm => onJm(),
            _ when this == Jo => onJo(),
            _ when this == Jp => onJp(),
            _ when this == Ke => onKe(),
            _ when this == Kg => onKg(),
            _ when this == Kh => onKh(),
            _ when this == Ki => onKi(),
            _ when this == Km => onKm(),
            _ when this == Kn => onKn(),
            _ when this == Kp => onKp(),
            _ when this == Kr => onKr(),
            _ when this == Kw => onKw(),
            _ when this == Ky => onKy(),
            _ when this == Kz => onKz(),
            _ when this == La => onLa(),
            _ when this == Lb => onLb(),
            _ when this == Lc => onLc(),
            _ when this == Li => onLi(),
            _ when this == Lk => onLk(),
            _ when this == Lr => onLr(),
            _ when this == Ls => onLs(),
            _ when this == Lt => onLt(),
            _ when this == Lu => onLu(),
            _ when this == Lv => onLv(),
            _ when this == Ly => onLy(),
            _ when this == Ma => onMa(),
            _ when this == Mc => onMc(),
            _ when this == Md => onMd(),
            _ when this == Me => onMe(),
            _ when this == Mf => onMf(),
            _ when this == Mg => onMg(),
            _ when this == Mh => onMh(),
            _ when this == Mk => onMk(),
            _ when this == Ml => onMl(),
            _ when this == Mm => onMm(),
            _ when this == Mn => onMn(),
            _ when this == Mo => onMo(),
            _ when this == Mp => onMp(),
            _ when this == Mq => onMq(),
            _ when this == Mr => onMr(),
            _ when this == Ms => onMs(),
            _ when this == Mt => onMt(),
            _ when this == Mu => onMu(),
            _ when this == Mv => onMv(),
            _ when this == Mw => onMw(),
            _ when this == Mx => onMx(),
            _ when this == My => onMy(),
            _ when this == Mz => onMz(),
            _ when this == Na => onNa(),
            _ when this == Nc => onNc(),
            _ when this == Ne => onNe(),
            _ when this == Nf => onNf(),
            _ when this == Ng => onNg(),
            _ when this == Ni => onNi(),
            _ when this == Nl => onNl(),
            _ when this == No => onNo(),
            _ when this == Np => onNp(),
            _ when this == Nr => onNr(),
            _ when this == Nu => onNu(),
            _ when this == Nz => onNz(),
            _ when this == Om => onOm(),
            _ when this == Pa => onPa(),
            _ when this == Pe => onPe(),
            _ when this == Pf => onPf(),
            _ when this == Pg => onPg(),
            _ when this == Ph => onPh(),
            _ when this == Pk => onPk(),
            _ when this == Pl => onPl(),
            _ when this == Pm => onPm(),
            _ when this == Pn => onPn(),
            _ when this == Pr => onPr(),
            _ when this == Ps => onPs(),
            _ when this == Pt => onPt(),
            _ when this == Pw => onPw(),
            _ when this == Py => onPy(),
            _ when this == Qa => onQa(),
            _ when this == Re => onRe(),
            _ when this == Ro => onRo(),
            _ when this == Rs => onRs(),
            _ when this == Ru => onRu(),
            _ when this == Rw => onRw(),
            _ when this == Sa => onSa(),
            _ when this == Sb => onSb(),
            _ when this == Sc => onSc(),
            _ when this == Sd => onSd(),
            _ when this == Se => onSe(),
            _ when this == Sg => onSg(),
            _ when this == Sh => onSh(),
            _ when this == Si => onSi(),
            _ when this == Sj => onSj(),
            _ when this == Sk => onSk(),
            _ when this == Sl => onSl(),
            _ when this == Sm => onSm(),
            _ when this == Sn => onSn(),
            _ when this == So => onSo(),
            _ when this == Sr => onSr(),
            _ when this == Ss => onSs(),
            _ when this == St => onSt(),
            _ when this == Sv => onSv(),
            _ when this == Sx => onSx(),
            _ when this == Sy => onSy(),
            _ when this == Sz => onSz(),
            _ when this == Tc => onTc(),
            _ when this == Td => onTd(),
            _ when this == Tf => onTf(),
            _ when this == Tg => onTg(),
            _ when this == Th => onTh(),
            _ when this == Tj => onTj(),
            _ when this == Tk => onTk(),
            _ when this == Tl => onTl(),
            _ when this == Tm => onTm(),
            _ when this == Tn => onTn(),
            _ when this == To => onTo(),
            _ when this == Tr => onTr(),
            _ when this == Tt => onTt(),
            _ when this == Tv => onTv(),
            _ when this == Tw => onTw(),
            _ when this == Tz => onTz(),
            _ when this == Ua => onUa(),
            _ when this == Ug => onUg(),
            _ when this == Um => onUm(),
            _ when this == Us => onUs(),
            _ when this == Uy => onUy(),
            _ when this == Uz => onUz(),
            _ when this == Va => onVa(),
            _ when this == Vc => onVc(),
            _ when this == Ve => onVe(),
            _ when this == Vg => onVg(),
            _ when this == Vi => onVi(),
            _ when this == Vn => onVn(),
            _ when this == Vu => onVu(),
            _ when this == Wf => onWf(),
            _ when this == Ws => onWs(),
            _ when this == Xk => onXk(),
            _ when this == Ye => onYe(),
            _ when this == Yt => onYt(),
            _ when this == Za => onZa(),
            _ when this == Zm => onZm(),
            _ when this == Zw => onZw(),
            _ => otherwise(Value)
        };

    public void Match(Action onAd,
        Action onAe,
        Action onAf,
        Action onAg,
        Action onAi,
        Action onAl,
        Action onAm,
        Action onAo,
        Action onAq,
        Action onAr,
        Action onAs,
        Action onAt,
        Action onAu,
        Action onAw,
        Action onAx,
        Action onAz,
        Action onBa,
        Action onBb,
        Action onBd,
        Action onBe,
        Action onBf,
        Action onBg,
        Action onBh,
        Action onBi,
        Action onBj,
        Action onBl,
        Action onBm,
        Action onBn,
        Action onBo,
        Action onBq,
        Action onBr,
        Action onBs,
        Action onBt,
        Action onBv,
        Action onBw,
        Action onBy,
        Action onBz,
        Action onCa,
        Action onCc,
        Action onCd,
        Action onCf,
        Action onCg,
        Action onCh,
        Action onCi,
        Action onCk,
        Action onCl,
        Action onCm,
        Action onCn,
        Action onCo,
        Action onCr,
        Action onCu,
        Action onCv,
        Action onCw,
        Action onCx,
        Action onCy,
        Action onCz,
        Action onDe,
        Action onDj,
        Action onDk,
        Action onDm,
        Action onDo,
        Action onDz,
        Action onEc,
        Action onEe,
        Action onEg,
        Action onEh,
        Action onEr,
        Action onEs,
        Action onEt,
        Action onFi,
        Action onFj,
        Action onFk,
        Action onFm,
        Action onFo,
        Action onFr,
        Action onGa,
        Action onGb,
        Action onGd,
        Action onGe,
        Action onGf,
        Action onGg,
        Action onGh,
        Action onGi,
        Action onGl,
        Action onGm,
        Action onGn,
        Action onGp,
        Action onGq,
        Action onGr,
        Action onGs,
        Action onGt,
        Action onGu,
        Action onGw,
        Action onGy,
        Action onHk,
        Action onHm,
        Action onHn,
        Action onHr,
        Action onHt,
        Action onHu,
        Action onId,
        Action onIe,
        Action onIl,
        Action onIm,
        Action onIn,
        Action onIo,
        Action onIq,
        Action onIr,
        Action onIsMember,
        Action onIt,
        Action onJe,
        Action onJm,
        Action onJo,
        Action onJp,
        Action onKe,
        Action onKg,
        Action onKh,
        Action onKi,
        Action onKm,
        Action onKn,
        Action onKp,
        Action onKr,
        Action onKw,
        Action onKy,
        Action onKz,
        Action onLa,
        Action onLb,
        Action onLc,
        Action onLi,
        Action onLk,
        Action onLr,
        Action onLs,
        Action onLt,
        Action onLu,
        Action onLv,
        Action onLy,
        Action onMa,
        Action onMc,
        Action onMd,
        Action onMe,
        Action onMf,
        Action onMg,
        Action onMh,
        Action onMk,
        Action onMl,
        Action onMm,
        Action onMn,
        Action onMo,
        Action onMp,
        Action onMq,
        Action onMr,
        Action onMs,
        Action onMt,
        Action onMu,
        Action onMv,
        Action onMw,
        Action onMx,
        Action onMy,
        Action onMz,
        Action onNa,
        Action onNc,
        Action onNe,
        Action onNf,
        Action onNg,
        Action onNi,
        Action onNl,
        Action onNo,
        Action onNp,
        Action onNr,
        Action onNu,
        Action onNz,
        Action onOm,
        Action onPa,
        Action onPe,
        Action onPf,
        Action onPg,
        Action onPh,
        Action onPk,
        Action onPl,
        Action onPm,
        Action onPn,
        Action onPr,
        Action onPs,
        Action onPt,
        Action onPw,
        Action onPy,
        Action onQa,
        Action onRe,
        Action onRo,
        Action onRs,
        Action onRu,
        Action onRw,
        Action onSa,
        Action onSb,
        Action onSc,
        Action onSd,
        Action onSe,
        Action onSg,
        Action onSh,
        Action onSi,
        Action onSj,
        Action onSk,
        Action onSl,
        Action onSm,
        Action onSn,
        Action onSo,
        Action onSr,
        Action onSs,
        Action onSt,
        Action onSv,
        Action onSx,
        Action onSy,
        Action onSz,
        Action onTc,
        Action onTd,
        Action onTf,
        Action onTg,
        Action onTh,
        Action onTj,
        Action onTk,
        Action onTl,
        Action onTm,
        Action onTn,
        Action onTo,
        Action onTr,
        Action onTt,
        Action onTv,
        Action onTw,
        Action onTz,
        Action onUa,
        Action onUg,
        Action onUm,
        Action onUs,
        Action onUy,
        Action onUz,
        Action onVa,
        Action onVc,
        Action onVe,
        Action onVg,
        Action onVi,
        Action onVn,
        Action onVu,
        Action onWf,
        Action onWs,
        Action onXk,
        Action onYe,
        Action onYt,
        Action onZa,
        Action onZm,
        Action onZw,
        Action<string> otherwise)
    {
        if (this == Ad) onAd();
        else if (this == Ae) onAe();
        else if (this == Af) onAf();
        else if (this == Ag) onAg();
        else if (this == Ai) onAi();
        else if (this == Al) onAl();
        else if (this == Am) onAm();
        else if (this == Ao) onAo();
        else if (this == Aq) onAq();
        else if (this == Ar) onAr();
        else if (this == As) onAs();
        else if (this == At) onAt();
        else if (this == Au) onAu();
        else if (this == Aw) onAw();
        else if (this == Ax) onAx();
        else if (this == Az) onAz();
        else if (this == Ba) onBa();
        else if (this == Bb) onBb();
        else if (this == Bd) onBd();
        else if (this == Be) onBe();
        else if (this == Bf) onBf();
        else if (this == Bg) onBg();
        else if (this == Bh) onBh();
        else if (this == Bi) onBi();
        else if (this == Bj) onBj();
        else if (this == Bl) onBl();
        else if (this == Bm) onBm();
        else if (this == Bn) onBn();
        else if (this == Bo) onBo();
        else if (this == Bq) onBq();
        else if (this == Br) onBr();
        else if (this == Bs) onBs();
        else if (this == Bt) onBt();
        else if (this == Bv) onBv();
        else if (this == Bw) onBw();
        else if (this == By) onBy();
        else if (this == Bz) onBz();
        else if (this == Ca) onCa();
        else if (this == Cc) onCc();
        else if (this == Cd) onCd();
        else if (this == Cf) onCf();
        else if (this == Cg) onCg();
        else if (this == Ch) onCh();
        else if (this == Ci) onCi();
        else if (this == Ck) onCk();
        else if (this == Cl) onCl();
        else if (this == Cm) onCm();
        else if (this == Cn) onCn();
        else if (this == Co) onCo();
        else if (this == Cr) onCr();
        else if (this == Cu) onCu();
        else if (this == Cv) onCv();
        else if (this == Cw) onCw();
        else if (this == Cx) onCx();
        else if (this == Cy) onCy();
        else if (this == Cz) onCz();
        else if (this == De) onDe();
        else if (this == Dj) onDj();
        else if (this == Dk) onDk();
        else if (this == Dm) onDm();
        else if (this == Do) onDo();
        else if (this == Dz) onDz();
        else if (this == Ec) onEc();
        else if (this == Ee) onEe();
        else if (this == Eg) onEg();
        else if (this == Eh) onEh();
        else if (this == Er) onEr();
        else if (this == Es) onEs();
        else if (this == Et) onEt();
        else if (this == Fi) onFi();
        else if (this == Fj) onFj();
        else if (this == Fk) onFk();
        else if (this == Fm) onFm();
        else if (this == Fo) onFo();
        else if (this == Fr) onFr();
        else if (this == Ga) onGa();
        else if (this == Gb) onGb();
        else if (this == Gd) onGd();
        else if (this == Ge) onGe();
        else if (this == Gf) onGf();
        else if (this == Gg) onGg();
        else if (this == Gh) onGh();
        else if (this == Gi) onGi();
        else if (this == Gl) onGl();
        else if (this == Gm) onGm();
        else if (this == Gn) onGn();
        else if (this == Gp) onGp();
        else if (this == Gq) onGq();
        else if (this == Gr) onGr();
        else if (this == Gs) onGs();
        else if (this == Gt) onGt();
        else if (this == Gu) onGu();
        else if (this == Gw) onGw();
        else if (this == Gy) onGy();
        else if (this == Hk) onHk();
        else if (this == Hm) onHm();
        else if (this == Hn) onHn();
        else if (this == Hr) onHr();
        else if (this == Ht) onHt();
        else if (this == Hu) onHu();
        else if (this == Id) onId();
        else if (this == Ie) onIe();
        else if (this == Il) onIl();
        else if (this == Im) onIm();
        else if (this == In) onIn();
        else if (this == Io) onIo();
        else if (this == Iq) onIq();
        else if (this == Ir) onIr();
        else if (this == IsMember) onIsMember();
        else if (this == It) onIt();
        else if (this == Je) onJe();
        else if (this == Jm) onJm();
        else if (this == Jo) onJo();
        else if (this == Jp) onJp();
        else if (this == Ke) onKe();
        else if (this == Kg) onKg();
        else if (this == Kh) onKh();
        else if (this == Ki) onKi();
        else if (this == Km) onKm();
        else if (this == Kn) onKn();
        else if (this == Kp) onKp();
        else if (this == Kr) onKr();
        else if (this == Kw) onKw();
        else if (this == Ky) onKy();
        else if (this == Kz) onKz();
        else if (this == La) onLa();
        else if (this == Lb) onLb();
        else if (this == Lc) onLc();
        else if (this == Li) onLi();
        else if (this == Lk) onLk();
        else if (this == Lr) onLr();
        else if (this == Ls) onLs();
        else if (this == Lt) onLt();
        else if (this == Lu) onLu();
        else if (this == Lv) onLv();
        else if (this == Ly) onLy();
        else if (this == Ma) onMa();
        else if (this == Mc) onMc();
        else if (this == Md) onMd();
        else if (this == Me) onMe();
        else if (this == Mf) onMf();
        else if (this == Mg) onMg();
        else if (this == Mh) onMh();
        else if (this == Mk) onMk();
        else if (this == Ml) onMl();
        else if (this == Mm) onMm();
        else if (this == Mn) onMn();
        else if (this == Mo) onMo();
        else if (this == Mp) onMp();
        else if (this == Mq) onMq();
        else if (this == Mr) onMr();
        else if (this == Ms) onMs();
        else if (this == Mt) onMt();
        else if (this == Mu) onMu();
        else if (this == Mv) onMv();
        else if (this == Mw) onMw();
        else if (this == Mx) onMx();
        else if (this == My) onMy();
        else if (this == Mz) onMz();
        else if (this == Na) onNa();
        else if (this == Nc) onNc();
        else if (this == Ne) onNe();
        else if (this == Nf) onNf();
        else if (this == Ng) onNg();
        else if (this == Ni) onNi();
        else if (this == Nl) onNl();
        else if (this == No) onNo();
        else if (this == Np) onNp();
        else if (this == Nr) onNr();
        else if (this == Nu) onNu();
        else if (this == Nz) onNz();
        else if (this == Om) onOm();
        else if (this == Pa) onPa();
        else if (this == Pe) onPe();
        else if (this == Pf) onPf();
        else if (this == Pg) onPg();
        else if (this == Ph) onPh();
        else if (this == Pk) onPk();
        else if (this == Pl) onPl();
        else if (this == Pm) onPm();
        else if (this == Pn) onPn();
        else if (this == Pr) onPr();
        else if (this == Ps) onPs();
        else if (this == Pt) onPt();
        else if (this == Pw) onPw();
        else if (this == Py) onPy();
        else if (this == Qa) onQa();
        else if (this == Re) onRe();
        else if (this == Ro) onRo();
        else if (this == Rs) onRs();
        else if (this == Ru) onRu();
        else if (this == Rw) onRw();
        else if (this == Sa) onSa();
        else if (this == Sb) onSb();
        else if (this == Sc) onSc();
        else if (this == Sd) onSd();
        else if (this == Se) onSe();
        else if (this == Sg) onSg();
        else if (this == Sh) onSh();
        else if (this == Si) onSi();
        else if (this == Sj) onSj();
        else if (this == Sk) onSk();
        else if (this == Sl) onSl();
        else if (this == Sm) onSm();
        else if (this == Sn) onSn();
        else if (this == So) onSo();
        else if (this == Sr) onSr();
        else if (this == Ss) onSs();
        else if (this == St) onSt();
        else if (this == Sv) onSv();
        else if (this == Sx) onSx();
        else if (this == Sy) onSy();
        else if (this == Sz) onSz();
        else if (this == Tc) onTc();
        else if (this == Td) onTd();
        else if (this == Tf) onTf();
        else if (this == Tg) onTg();
        else if (this == Th) onTh();
        else if (this == Tj) onTj();
        else if (this == Tk) onTk();
        else if (this == Tl) onTl();
        else if (this == Tm) onTm();
        else if (this == Tn) onTn();
        else if (this == To) onTo();
        else if (this == Tr) onTr();
        else if (this == Tt) onTt();
        else if (this == Tv) onTv();
        else if (this == Tw) onTw();
        else if (this == Tz) onTz();
        else if (this == Ua) onUa();
        else if (this == Ug) onUg();
        else if (this == Um) onUm();
        else if (this == Us) onUs();
        else if (this == Uy) onUy();
        else if (this == Uz) onUz();
        else if (this == Va) onVa();
        else if (this == Vc) onVc();
        else if (this == Ve) onVe();
        else if (this == Vg) onVg();
        else if (this == Vi) onVi();
        else if (this == Vn) onVn();
        else if (this == Vu) onVu();
        else if (this == Wf) onWf();
        else if (this == Ws) onWs();
        else if (this == Xk) onXk();
        else if (this == Ye) onYe();
        else if (this == Yt) onYt();
        else if (this == Za) onZa();
        else if (this == Zm) onZm();
        else if (this == Zw) onZw();
        else otherwise(Value);
    }
}
