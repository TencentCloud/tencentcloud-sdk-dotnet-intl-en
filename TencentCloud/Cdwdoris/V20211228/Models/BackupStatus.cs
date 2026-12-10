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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class BackupStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Backup task ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public long? JobId{ get; set; }

        /// <summary>
        /// Snapshot name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotName")]
        public string SnapshotName{ get; set; }

        /// <summary>
        /// Database name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbName")]
        public string DbName{ get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// Backup object
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupObjects")]
        public string BackupObjects{ get; set; }

        /// <summary>
        /// Creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Snapshot end time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotFinishedTime")]
        public string SnapshotFinishedTime{ get; set; }

        /// <summary>
        /// Upload end time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UploadFinishedTime")]
        public string UploadFinishedTime{ get; set; }

        /// <summary>
        /// End time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishedTime")]
        public string FinishedTime{ get; set; }

        /// <summary>
        /// Unfinished tasks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnfinishedTasks")]
        public string UnfinishedTasks{ get; set; }

        /// <summary>
        /// Progress
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public string Progress{ get; set; }

        /// <summary>
        /// Error message
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskErrMsg")]
        public string TaskErrMsg{ get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Timeout information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public long? Timeout{ get; set; }

        /// <summary>
        /// Backup instance ID
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupJobId")]
        public long? BackupJobId{ get; set; }

        /// <summary>
        /// The ID of the snapshoit corresponding to the instance
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public long? TaskId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "SnapshotName", this.SnapshotName);
            this.SetParamSimple(map, prefix + "DbName", this.DbName);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "BackupObjects", this.BackupObjects);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "SnapshotFinishedTime", this.SnapshotFinishedTime);
            this.SetParamSimple(map, prefix + "UploadFinishedTime", this.UploadFinishedTime);
            this.SetParamSimple(map, prefix + "FinishedTime", this.FinishedTime);
            this.SetParamSimple(map, prefix + "UnfinishedTasks", this.UnfinishedTasks);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "TaskErrMsg", this.TaskErrMsg);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "BackupJobId", this.BackupJobId);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
        }
    }
}

