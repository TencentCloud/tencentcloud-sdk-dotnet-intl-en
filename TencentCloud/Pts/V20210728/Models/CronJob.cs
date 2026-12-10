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

namespace TencentCloud.Pts.V20210728.Models
{
    using System.Collections.Generic;

    public class CronJob : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cron job ID.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CronJobId")]
        public string CronJobId{ get; set; }

        /// <summary>
        /// Cron job name.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Project ID.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// Scenario ID.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScenarioId")]
        public string ScenarioId{ get; set; }

        /// <summary>
        /// Scenario name.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScenarioName")]
        public string ScenarioName{ get; set; }

        /// <summary>
        /// Cron expression.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CronExpression")]
        public string CronExpression{ get; set; }

        /// <summary>
        /// End time.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// Abort reason.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AbortReason")]
        public long? AbortReason{ get; set; }

        /// <summary>
        /// Cron job status.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Notice ID.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoticeId")]
        public string NoticeId{ get; set; }

        /// <summary>
        /// Create time.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// Update time.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }

        /// <summary>
        /// Execution frequency type: 1, execute once only; 2, Daily; 3, Weekly; 4, Advanced mode using cron expression.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrequencyType")]
        public long? FrequencyType{ get; set; }

        /// <summary>
        /// Note.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Note")]
        public string Note{ get; set; }

        /// <summary>
        /// Cron job initiator.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobOwner")]
        public string JobOwner{ get; set; }

        /// <summary>
        /// App ID.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// Account uin.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Sub account uin.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAccountUin")]
        public string SubAccountUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CronJobId", this.CronJobId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "ScenarioId", this.ScenarioId);
            this.SetParamSimple(map, prefix + "ScenarioName", this.ScenarioName);
            this.SetParamSimple(map, prefix + "CronExpression", this.CronExpression);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "AbortReason", this.AbortReason);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "NoticeId", this.NoticeId);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamSimple(map, prefix + "FrequencyType", this.FrequencyType);
            this.SetParamSimple(map, prefix + "Note", this.Note);
            this.SetParamSimple(map, prefix + "JobOwner", this.JobOwner);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "SubAccountUin", this.SubAccountUin);
        }
    }
}

