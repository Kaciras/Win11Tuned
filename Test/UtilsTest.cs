using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static System.Environment;

namespace Win11Tuned.Test;

[TestClass]
public sealed class UtilsTest
{
	[DataRow("Resources/Calculator.lnk", @"\system32\calc.exe")]
	[DataRow("Resources/Excel 2016.lnk", @"\Installer\{90160000-0011-0000-1000-0000000FF1CE}\xlicons.exe")]
	[TestMethod]
	public void GetShortcutTarget(string lnk, string subpath)
	{
		var excepted = GetFolderPath(SpecialFolder.Windows) + subpath;
		var target = Utils.GetShortcutTarget(lnk);

		// 拿到的路径可能大小写不一样，但 Windows 是大小写无关的，这里转换一下。
		Assert.AreEqual(excepted.ToLower(), target.ToLower());
	}

	/*
	 * 这个快捷方式在新装 Win8.1 中存在，文件内容全是0，完全没有任何意义。
	 * 但 FolderItem.IsLink 却返回 true，故本项目也认为它是一个快捷方式，目标为 null。
	 */
	[TestMethod]
	public void GetShortcutTargetInvalid()
	{
		Assert.IsNull(Utils.GetShortcutTarget("Resources/Fax Recipient.lnk"));
	}

	[DataRow("not/exists/folder")]
	[DataRow("Resources/Calculator")]
	[TestMethod]
	public void GetShortcutTargetFileNotExists(string file)
	{
		Assert.Throws<FileNotFoundException>(() => Utils.GetShortcutTarget(file));
	}

	[TestMethod]
	public void GetShortcutTargetWhenFileIsNotALink()
	{
		Assert.Throws<InvalidOperationException>(() => Utils.GetShortcutTarget("Resources/config.ini"));
	}

	[DataRow("@INVALID_VALUE")]
	[DataRow("shell32.dll,INVALID")]
	[DataRow("")]
	[TestMethod]
	public void ExtractStringWithInvalidText(string value)
	{
        Assert.Throws<FormatException>(() => Utils.ExtractStringResource(value));
	}

	[TestMethod]
	public void ExtractStringFromInf()
	{
		var value = "@oem20.inf,%hpanalyticscomp%;HP Analytics service";
		Assert.AreEqual("HP Analytics service", Utils.ExtractStringResource(value));
	}

	[Ignore("总是出现莫名其妙的错误 6")]
	[TestMethod]
	public void ExtractStringFromDLL()
	{
		var text = Utils.ExtractStringFromDLL(@"shell32.dll", 51330);
		Assert.AreEqual("解决所选项的同步错误", text);
	}
}
