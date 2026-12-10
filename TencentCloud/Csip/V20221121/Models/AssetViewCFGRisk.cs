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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class AssetViewCFGRisk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Unique ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Configuration name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFGName")]
        public string CFGName{ get; set; }

        /// <summary>
        /// Check type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckType")]
        public string CheckType{ get; set; }

        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Instance name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Instance type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// Affect assets
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectAsset")]
        public string AffectAsset{ get; set; }

        /// <summary>
        /// Risk level. low: low risk. high: high risk. middle: medium risk. info: notification. extreme: critical.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// First Recognition Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTime")]
        public string FirstTime{ get; set; }

        /// <summary>
        /// Latest Recognition Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecentTime")]
        public string RecentTime{ get; set; }

        /// <summary>
        /// Source.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("From")]
        public string From{ get; set; }

        /// <summary>
        /// Status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Relevant standards
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFGSTD")]
        public string CFGSTD{ get; set; }

        /// <summary>
        /// Configuration detail
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFGDescribe")]
        public string CFGDescribe{ get; set; }

        /// <summary>
        /// Fixing suggestion
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFGFix")]
        public string CFGFix{ get; set; }

        /// <summary>
        /// Help Document Link
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFGHelpURL")]
        public string CFGHelpURL{ get; set; }

        /// <summary>
        /// Front-end Usage Index
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public string Index{ get; set; }

        /// <summary>
        /// User appid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// User Nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nick")]
        public string Nick{ get; set; }

        /// <summary>
        /// User UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// This field is displayed when the asset type is LBL, to help locate the specific LB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClbId")]
        public string ClbId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "CFGName", this.CFGName);
            this.SetParamSimple(map, prefix + "CheckType", this.CheckType);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "AffectAsset", this.AffectAsset);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
            this.SetParamSimple(map, prefix + "RecentTime", this.RecentTime);
            this.SetParamSimple(map, prefix + "From", this.From);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CFGSTD", this.CFGSTD);
            this.SetParamSimple(map, prefix + "CFGDescribe", this.CFGDescribe);
            this.SetParamSimple(map, prefix + "CFGFix", this.CFGFix);
            this.SetParamSimple(map, prefix + "CFGHelpURL", this.CFGHelpURL);
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Nick", this.Nick);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "ClbId", this.ClbId);
        }
    }
}

