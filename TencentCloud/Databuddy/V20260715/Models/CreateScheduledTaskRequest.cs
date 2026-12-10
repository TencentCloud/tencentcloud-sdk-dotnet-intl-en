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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class CreateScheduledTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Task name, up to 256 characters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Task prompt</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>Six-field cron expression</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schedule")]
        public string Schedule{ get; set; }

        /// <summary>
        /// <p>Session type: 1=data analysis, 2=data engineering</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionType")]
        public long? SessionType{ get; set; }

        /// <summary>
        /// <p>Scheduling type: 1=daily, 2=interval, 3=once</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleType")]
        public long? ScheduleType{ get; set; }

        /// <summary>
        /// <p>Analysis space ID associated with the data analysis task</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceId")]
        public string AnalysisSpaceId{ get; set; }

        /// <summary>
        /// <p>List of skill IDs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillIds")]
        public string SkillIds{ get; set; }

        /// <summary>
        /// <p>Model ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// <p>Millisecond timestamp string of local midnight in the Shanghai time zone; 0 means not passed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>Millisecond timestamp string of local midnight in the Shanghai time zone; 0 means not passed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>List of MCP IDs (mcpconnectionid)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MCPIds")]
        public string MCPIds{ get; set; }

        /// <summary>
        /// <p>List of files newly uploaded this time, referenced in the Prompt through the placeholder [file:FileId/Name]; Written once to the task sandbox /root/uploads/{FileId}/{Name} upon creation, and not stored in the database.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Files")]
        public ScheduledTaskFile[] Files{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "Schedule", this.Schedule);
            this.SetParamSimple(map, prefix + "SessionType", this.SessionType);
            this.SetParamSimple(map, prefix + "ScheduleType", this.ScheduleType);
            this.SetParamSimple(map, prefix + "AnalysisSpaceId", this.AnalysisSpaceId);
            this.SetParamSimple(map, prefix + "SkillIds", this.SkillIds);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "MCPIds", this.MCPIds);
            this.SetParamArrayObj(map, prefix + "Files.", this.Files);
        }
    }
}

