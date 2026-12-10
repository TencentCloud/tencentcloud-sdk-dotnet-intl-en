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

    public class DescribeTaskLogURLRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 0: Preview; 1: Download
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Group Account Member ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// Task Report ID List
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportItemKeyList")]
        public ReportItemKey[] ReportItemKeyList{ get; set; }

        /// <summary>
        /// List of Task IDs in the Report
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportTaskIdList")]
        public ReportTaskIdList[] ReportTaskIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArrayObj(map, prefix + "ReportItemKeyList.", this.ReportItemKeyList);
            this.SetParamArrayObj(map, prefix + "ReportTaskIdList.", this.ReportTaskIdList);
        }
    }
}

