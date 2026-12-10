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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class BaselineItemDetect : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Item ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemId")]
        public long? ItemId{ get; set; }

        /// <summary>
        /// Item Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemName")]
        public string ItemName{ get; set; }

        /// <summary>
        /// Item Description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemDesc")]
        public string ItemDesc{ get; set; }

        /// <summary>
        /// Fixing Method
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixMethod")]
        public string FixMethod{ get; set; }

        /// <summary>
        /// Rule
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// 0: Failed; 1: Ignored; 3: Passed; 5: Under detection
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectStatus")]
        public long? DetectStatus{ get; set; }

        /// <summary>
        /// Risk level
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public long? Level{ get; set; }

        /// <summary>
        /// Number of affected servers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostCount")]
        public long? HostCount{ get; set; }

        /// <summary>
        /// First detection time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTime")]
        public string FirstTime{ get; set; }

        /// <summary>
        /// Last detection time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastTime")]
        public string LastTime{ get; set; }

        /// <summary>
        /// Detection result; JSON string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectResult")]
        public string DetectResult{ get; set; }

        /// <summary>
        /// Rule ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public long? RuleId{ get; set; }

        /// <summary>
        /// Number of servers passed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassedHostCount")]
        public long? PassedHostCount{ get; set; }

        /// <summary>
        /// Number of servers failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotPassedHostCount")]
        public long? NotPassedHostCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ItemId", this.ItemId);
            this.SetParamSimple(map, prefix + "ItemName", this.ItemName);
            this.SetParamSimple(map, prefix + "ItemDesc", this.ItemDesc);
            this.SetParamSimple(map, prefix + "FixMethod", this.FixMethod);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "DetectStatus", this.DetectStatus);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "HostCount", this.HostCount);
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
            this.SetParamSimple(map, prefix + "LastTime", this.LastTime);
            this.SetParamSimple(map, prefix + "DetectResult", this.DetectResult);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "PassedHostCount", this.PassedHostCount);
            this.SetParamSimple(map, prefix + "NotPassedHostCount", this.NotPassedHostCount);
        }
    }
}

