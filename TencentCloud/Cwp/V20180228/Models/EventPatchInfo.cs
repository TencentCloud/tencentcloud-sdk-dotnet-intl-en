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

    public class EventPatchInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Patch name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Patch Number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbNo")]
        public string KbNo{ get; set; }

        /// <summary>
        /// Disclosure time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishTime")]
        public string PublishTime{ get; set; }

        /// <summary>
        /// Number of affected hosts.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectHostCount")]
        public ulong? EffectHostCount{ get; set; }

        /// <summary>
        /// Number of associated vulnerabilities
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelateVulCount")]
        public ulong? RelateVulCount{ get; set; }

        /// <summary>
        /// Associated vulnerability ID array
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelateVulList")]
        public string[] RelateVulList{ get; set; }

        /// <summary>
        /// Whether it is the latest disclosure [0: no | 1: yes], no by default
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNew")]
        public long? IsNew{ get; set; }

        /// <summary>
        /// Last scan time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTime")]
        public string LastScanTime{ get; set; }

        /// <summary>
        /// 0 pending, 1 ignored, 3 fixed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Prerequisite for installing the kb is generally other KBs, and there may be multiple, with KBs separated by ", "
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbPreCondition")]
        public string KbPreCondition{ get; set; }

        /// <summary>
        /// Name of the windows product associated with the kb
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedProduct")]
        public string RelatedProduct{ get; set; }

        /// <summary>
        /// Patch ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbId")]
        public ulong? KbId{ get; set; }

        /// <summary>
        /// Related kb event id collection
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ids")]
        public string Ids{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "KbNo", this.KbNo);
            this.SetParamSimple(map, prefix + "PublishTime", this.PublishTime);
            this.SetParamSimple(map, prefix + "EffectHostCount", this.EffectHostCount);
            this.SetParamSimple(map, prefix + "RelateVulCount", this.RelateVulCount);
            this.SetParamArraySimple(map, prefix + "RelateVulList.", this.RelateVulList);
            this.SetParamSimple(map, prefix + "IsNew", this.IsNew);
            this.SetParamSimple(map, prefix + "LastScanTime", this.LastScanTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "KbPreCondition", this.KbPreCondition);
            this.SetParamSimple(map, prefix + "RelatedProduct", this.RelatedProduct);
            this.SetParamSimple(map, prefix + "KbId", this.KbId);
            this.SetParamSimple(map, prefix + "Ids", this.Ids);
        }
    }
}

