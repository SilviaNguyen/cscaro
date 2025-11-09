using System.Text.Json;
using System.Text.Json.Serialization;
namespace Shared;
public static class Jsonl{
    public static readonly JsonSerializerOptions Options=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,DefaultIgnoreCondition=JsonIgnoreCondition.WhenWritingNull,WriteIndented=false};
    public static string Encode<T>(T obj)=>JsonSerializer.Serialize(obj,Options)+"\n";
}
public enum MsgKind{Hello,JoinQueue,Start,BoardUpdate,Move,GameOver,Error,Heartbeat,HistoryRequest,HistoryResponse,Chat}
public record NetMsg(MsgKind Kind,string? PlayerId=null,string? Room=null,int? X=null,int? Y=null,string? Text=null,string? Error=null,string? Winner=null,int? Size=null,string? YourMark=null,int? Turn=null,int? MoveTimeMs=null,int? RemainXMs=null,int? RemainOMs=null,List<MoveRec>? Moves=null,List<GameHistory>? Histories=null);
public record MoveRec(int Turn,string PlayerId,string Mark,int X,int Y,DateTime AtUtc);
public class Board{
    public int Size{get;} private readonly string[,] _cells;
    public Board(int size=15){Size=size;_cells=new string[size,size];for(int i=0;i<size;i++)for(int j=0;j<size;j++)_cells[i,j]="";}
    public bool InBounds(int x,int y)=>x>=0&&x<Size&&y>=0&&y<Size;
    public bool IsEmpty(int x,int y)=>InBounds(x,y)&&_cells[x,y]=="";
    public bool Place(int x,int y,string mark){if(!IsEmpty(x,y))return false;_cells[x,y]=mark;return true;}
    public string? CheckWinner(int lx,int ly,string m){int[][] d=new[]{new[]{1,0},new[]{0,1},new[]{1,1},new[]{1,-1}};foreach(var v in d){int c=1;c+=Cnt(lx,ly,v[0],v[1],m);c+=Cnt(lx,ly,-v[0],-v[1],m);if(c>=5)return m;}return null;}
    private int Cnt(int x,int y,int dx,int dy,string m){int c=0,i=x+dx,j=y+dy;while(InBounds(i,j)&&_cells[i,j]==m){c++;i+=dx;j+=dy;}return c;}
}
public record GameHistory(string Id,DateTime StartedUtc,DateTime? EndedUtc,string PlayerX,string PlayerO,string? Winner,int Size,int MoveTimeMs,List<MoveRec> Moves);
