using UnityEngine;

namespace App
{
	public class GameColor : SingletonScriptableObject<GameColor>
	{
		public Color サンプル = Color.white;
		public Color 進撃可能位置 = new Color(0.75f, 1f, 1f, 0.75f);
		public Color 進撃禁止位置 = new Color(1f, 0.75f, 0.88f, 0.75f);
		public Color 進撃選択位置 = new Color(0.5f, 1f, 0.5f, 0.75f);
		public Color 文字デフォルト = new Color(1f, 1f, 1f, 1f);
		public Color 文字不可 = new Color(0.6f, 0.6f, 0.6f, 1f);
		public Color 文字ヘルプ = new Color(1f, 1f, 1f, 1f);
		public Color 文字錬成 = new Color(1f, 1f, 1f, 1f);
		public Color 数値上昇 = new Color(1f, 1f, 1f, 1f);
		public Color 数値下降 = new Color(1f, 0f, 0f, 1f);
		public Color 数値上限 = new Color(1f, 1f, 1f, 1f);
		public Color 数値不足 = new Color(1f, 0f, 0f, 1f);
		public Color エンゲージ技コマンド = new Color(1f, 1f, 1f, 1f);
		public Color エンゲージ技コマンド不可 = new Color(1f, 1f, 1f, 1f);
		public Color 緑文字コマンド = new Color(1f, 1f, 1f, 1f);
		public Color 黄色文字 = new Color(1f, 1f, 1f, 1f);
		public Color 支援会話不可 = new Color(1f, 1f, 1f, 1f);
		public Color SkillE = new Color(1f, 1f, 1f, 1f);
		public Color デフォルトカラー = new Color(1f, 1f, 1f, 1f);
		public Color セカンドカラー = new Color(1f, 1f, 1f, 1f);
		public Color ダイアログ = new Color(1f, 1f, 1f, 1f);
		public Color 選択不可カラー = new Color(0.6f, 0.6f, 0.6f, 1f);
		public Color ページナビON = new Color(1f, 1f, 1f, 1f);
		public Color ページナビOFF = new Color(0f, 0f, 0f, 1f);
		public Color 種類アイコン選択 = new Color(1f, 1f, 1f, 1f);
		public Color 種類アイコン非選択 = new Color(1f, 1f, 1f, 1f);
		public Color マップカーソル白 = new Color(1f, 1f, 1f, 1f);
		public Color マップカーソル赤 = new Color(1f, 0f, 0f, 1f);
		public Color 待機中 = new Color(0.5f, 0.5f, 0.5f, 1f);
		public Color 個別危険範囲を表示中 = new Color(1f, 0.5f, 0.5f, 1f);
		public Color 紋章士リング = new Color(0.16f, 0.37f, 0.8f, 0.6f);
		public Color 闇紋章士リング = new Color(0.8f, 0.16f, 0.36f, 0.6f);
		public Color ウィンドウ無効 = new Color(1f, 1f, 1f, 1f);
		public Color 被支援発光 = new Color(1f, 1f, 1f, 1f);
		public Color 被支援輪郭 = new Color(1f, 1f, 1f, 1f);
		public GameColor()
		{
		}
	}
}
