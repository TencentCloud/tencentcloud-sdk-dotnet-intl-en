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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class ExportJobInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Job ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobID")]
        public string JobID{ get; set; }

        /// <summary>
        /// Job name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobName")]
        public string JobName{ get; set; }

        /// <summary>
        /// Source
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// Export status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExportStatus")]
        public string ExportStatus{ get; set; }

        /// <summary>
        /// Export progress
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExportProgress")]
        public long? ExportProgress{ get; set; }

        /// <summary>
        /// Reason for failure
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureMsg")]
        public string FailureMsg{ get; set; }

        /// <summary>
        /// Timeout threshold
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public string Timeout{ get; set; }

        /// <summary>
        /// Insertion time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InsertTime")]
        public string InsertTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobID", this.JobID);
            this.SetParamSimple(map, prefix + "JobName", this.JobName);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "ExportStatus", this.ExportStatus);
            this.SetParamSimple(map, prefix + "ExportProgress", this.ExportProgress);
            this.SetParamSimple(map, prefix + "FailureMsg", this.FailureMsg);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "InsertTime", this.InsertTime);
        }
    }
}

