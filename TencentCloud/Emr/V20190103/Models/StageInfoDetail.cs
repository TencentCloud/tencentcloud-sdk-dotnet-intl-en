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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class StageInfoDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Step.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stage")]
        public string Stage{ get; set; }

        /// <summary>
        /// Step name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Whether it is displayed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShow")]
        public bool? IsShow{ get; set; }

        /// <summary>
        /// Whether it is a sub-flow.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSubFlow")]
        public bool? IsSubFlow{ get; set; }

        /// <summary>
        /// Sub-flow tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubFlowFlag")]
        public string SubFlowFlag{ get; set; }

        /// <summary>
        /// Step running status. Valid values: 0 (not started), 1 (in progress), 2 (completed), 3 (partially completed), and -1 (failed).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Step running status description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// Running progress.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public float? Progress{ get; set; }

        /// <summary>
        /// Start time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Starttime")]
        public string Starttime{ get; set; }

        /// <summary>
        /// End time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Endtime")]
        public string Endtime{ get; set; }

        /// <summary>
        /// Whether detailed information is included.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HadWoodDetail")]
        public bool? HadWoodDetail{ get; set; }

        /// <summary>
        /// Wood sub-flow ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WoodJobId")]
        public ulong? WoodJobId{ get; set; }

        /// <summary>
        /// Multi-language version key.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LanguageKey")]
        public string LanguageKey{ get; set; }

        /// <summary>
        /// Reason for the stage failure.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedReason")]
        public string FailedReason{ get; set; }

        /// <summary>
        /// Step duration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeConsuming")]
        public string TimeConsuming{ get; set; }

        /// <summary>
        /// ID used by the frontend.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Stage", this.Stage);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "IsShow", this.IsShow);
            this.SetParamSimple(map, prefix + "IsSubFlow", this.IsSubFlow);
            this.SetParamSimple(map, prefix + "SubFlowFlag", this.SubFlowFlag);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "Starttime", this.Starttime);
            this.SetParamSimple(map, prefix + "Endtime", this.Endtime);
            this.SetParamSimple(map, prefix + "HadWoodDetail", this.HadWoodDetail);
            this.SetParamSimple(map, prefix + "WoodJobId", this.WoodJobId);
            this.SetParamSimple(map, prefix + "LanguageKey", this.LanguageKey);
            this.SetParamSimple(map, prefix + "FailedReason", this.FailedReason);
            this.SetParamSimple(map, prefix + "TimeConsuming", this.TimeConsuming);
            this.SetParamSimple(map, prefix + "Id", this.Id);
        }
    }
}

