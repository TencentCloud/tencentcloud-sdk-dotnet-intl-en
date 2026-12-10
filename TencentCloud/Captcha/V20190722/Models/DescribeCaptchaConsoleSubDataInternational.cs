/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Captcha.V20190722.Models
{
    using System.Collections.Generic;

    public class DescribeCaptchaConsoleSubDataInternational : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Verification code id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaptchaAppId")]
        public long? CaptchaAppId{ get; set; }

        /// <summary>
        /// <p>Verification name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// <p>Separate domain names with commas</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>Random key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptKey")]
        public string EncryptKey{ get; set; }

        /// <summary>
        /// <p>Verification scenario</p><p>Enumeration values:</p><ul><li>1: Account</li><li>2: SMS</li><li>3: Promotion</li><li>4: Comment</li><li>5: Data protection</li><li>6: Other</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// <p>Validation type</p><p>Enumeration values:</p><ul><li>1: Invisible verification. UserSetCapType input 1, DisableInvisibleSwitch must be 2</li><li>2: Sliding puzzle</li><li>8: Graphical point selection</li><li>9: Voice verification</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserSetCapType")]
        public long? UserSetCapType{ get; set; }

        /// <summary>
        /// <p>Intelligent verification-free</p><p>Enumeration values:</p><ul><li>0: disable</li><li>1: enable</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoVerifyRule")]
        public long? NoVerifyRule{ get; set; }

        /// <summary>
        /// <p>Language</p><p>Enumeration values:</p><ul><li>1: Self adaptive</li><li>2052: Simplified</li><li>1028: Traditional</li><li>1033: English</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaptchaLanguage")]
        public string CaptchaLanguage{ get; set; }

        /// <summary>
        /// <p>Verification level</p><p>Enumeration values:</p><ul><li>1: Experience-oriented</li><li>2: Balanced</li><li>3: Security-focused</li></ul><p>Default value: 1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifyRank")]
        public long? VerifyRank{ get; set; }

        /// <summary>
        /// <p>Client type</p><p>Enumeration values:</p><ul><li>web: For web scenario usage</li><li>android: For Android client usage</li><li>ios: For iOS client usage</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelInfo")]
        public string ChannelInfo{ get; set; }

        /// <summary>
        /// <p>Interception mode</p><p>Enumeration values:</p><ul><li>block: interception mode</li><li>notify: perception mode</li></ul><p>Default value: notify</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefendMode")]
        public string DefendMode{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Whether to enable captchaAppid encryption</p><p>Enumeration values:</p><ul><li>0: Off</li><li>1: On</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckAppidSwitch")]
        public long? CheckAppidSwitch{ get; set; }

        /// <summary>
        /// <p>Resource tag.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string[] Tags{ get; set; }

        /// <summary>
        /// <p>Whether to enable non-repeating IV</p><p>Enumeration values:</p><ul><li>0: Disabled</li><li>1: Enabled</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckIvSwitch")]
        public long? CheckIvSwitch{ get; set; }

        /// <summary>
        /// <p>Verification mechanism</p><p>Enumeration values:</p><ul><li>0: One-Click Verification</li><li>1: Always verify</li><li>2: Invisible verification. DisableInvisibleSwitch input 2, UserSetCapType must be 1</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableInvisibleSwitch")]
        public string DisableInvisibleSwitch{ get; set; }

        /// <summary>
        /// <p>Web domain name</p><p>Valid only when ChannelInfo is web</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifyDomain")]
        public string VerifyDomain{ get; set; }

        /// <summary>
        /// <p>app BundleId</p><p>Valid only when ChannelInfo is ios</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifyBundleId")]
        public string VerifyBundleId{ get; set; }

        /// <summary>
        /// <p>app package</p><p>Only valid when ChannelInfo is android</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifyPackage")]
        public string VerifyPackage{ get; set; }

        /// <summary>
        /// <p>Checkbox display method</p><p>Enumeration values:</p><ul><li>0: simplified version</li><li>1: basic version</li><li>2: invisible version</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckBoxStyle")]
        public string CheckBoxStyle{ get; set; }

        /// <summary>
        /// <p>Customer type</p><p>Enumeration values:</p><ul><li>0: General user</li><li>1: waf</li><li>2: EO</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerType")]
        public string CustomerType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CaptchaAppId", this.CaptchaAppId);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "EncryptKey", this.EncryptKey);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "UserSetCapType", this.UserSetCapType);
            this.SetParamSimple(map, prefix + "NoVerifyRule", this.NoVerifyRule);
            this.SetParamSimple(map, prefix + "CaptchaLanguage", this.CaptchaLanguage);
            this.SetParamSimple(map, prefix + "VerifyRank", this.VerifyRank);
            this.SetParamSimple(map, prefix + "ChannelInfo", this.ChannelInfo);
            this.SetParamSimple(map, prefix + "DefendMode", this.DefendMode);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "CheckAppidSwitch", this.CheckAppidSwitch);
            this.SetParamArraySimple(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "CheckIvSwitch", this.CheckIvSwitch);
            this.SetParamSimple(map, prefix + "DisableInvisibleSwitch", this.DisableInvisibleSwitch);
            this.SetParamSimple(map, prefix + "VerifyDomain", this.VerifyDomain);
            this.SetParamSimple(map, prefix + "VerifyBundleId", this.VerifyBundleId);
            this.SetParamSimple(map, prefix + "VerifyPackage", this.VerifyPackage);
            this.SetParamSimple(map, prefix + "CheckBoxStyle", this.CheckBoxStyle);
            this.SetParamSimple(map, prefix + "CustomerType", this.CustomerType);
        }
    }
}

