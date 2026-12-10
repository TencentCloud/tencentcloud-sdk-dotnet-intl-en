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

namespace TencentCloud.Tke.V20220501.Models
{
    using System.Collections.Generic;

    public class NativeNodePoolInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Scaling configuration
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scaling")]
        public MachineSetScaling Scaling{ get; set; }

        /// <summary>
        /// Subnet list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetIds")]
        public string[] SubnetIds{ get; set; }

        /// <summary>
        /// Security group list
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// Automatic upgrade configuration
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeSettings")]
        public MachineUpgradeSettings UpgradeSettings{ get; set; }

        /// <summary>
        /// Whether to enable self-healing capability
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRepair")]
        public bool? AutoRepair{ get; set; }

        /// <summary>
        /// Node billing type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceChargeType")]
        public string InstanceChargeType{ get; set; }

        /// <summary>
        /// Billing configuration of monthly subscription models
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceChargePrepaid")]
        public InstanceChargePrepaid InstanceChargePrepaid{ get; set; }

        /// <summary>
        /// System disk configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDisk")]
        public Disk SystemDisk{ get; set; }

        /// <summary>
        /// Key ID list
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyIds")]
        public string[] KeyIds{ get; set; }

        /// <summary>
        /// Machine system configuration
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Management")]
        public ManagementConfig Management{ get; set; }

        /// <summary>
        /// Fault self-healing rule name
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckPolicyName")]
        public string HealthCheckPolicyName{ get; set; }

        /// <summary>
        /// hostname pattern string of native node pools
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostNamePattern")]
        public string HostNamePattern{ get; set; }

        /// <summary>
        /// kubelet custom parameters
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KubeletArgs")]
        public string[] KubeletArgs{ get; set; }

        /// <summary>
        /// Predefined script
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lifecycle")]
        public LifecycleConfig Lifecycle{ get; set; }

        /// <summary>
        /// Runtime root directory
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuntimeRootDir")]
        public string RuntimeRootDir{ get; set; }

        /// <summary>
        /// Whether to enable Auto Scaling (AS)
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableAutoscaling")]
        public bool? EnableAutoscaling{ get; set; }

        /// <summary>
        /// List of models
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypes")]
        public string[] InstanceTypes{ get; set; }

        /// <summary>
        /// Desired node count
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Replicas")]
        public long? Replicas{ get; set; }

        /// <summary>
        /// Number of ready machines
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadyReplicas")]
        public long? ReadyReplicas{ get; set; }

        /// <summary>
        /// Public network bandwidth configuration
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternetAccessible")]
        public InternetAccessible InternetAccessible{ get; set; }

        /// <summary>
        /// Data disk of native node pools
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDisks")]
        public DataDisk[] DataDisks{ get; set; }

        /// <summary>
        /// Native node models: Native, NativeCVM
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineType")]
        public string MachineType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Scaling.", this.Scaling);
            this.SetParamArraySimple(map, prefix + "SubnetIds.", this.SubnetIds);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamObj(map, prefix + "UpgradeSettings.", this.UpgradeSettings);
            this.SetParamSimple(map, prefix + "AutoRepair", this.AutoRepair);
            this.SetParamSimple(map, prefix + "InstanceChargeType", this.InstanceChargeType);
            this.SetParamObj(map, prefix + "InstanceChargePrepaid.", this.InstanceChargePrepaid);
            this.SetParamObj(map, prefix + "SystemDisk.", this.SystemDisk);
            this.SetParamArraySimple(map, prefix + "KeyIds.", this.KeyIds);
            this.SetParamObj(map, prefix + "Management.", this.Management);
            this.SetParamSimple(map, prefix + "HealthCheckPolicyName", this.HealthCheckPolicyName);
            this.SetParamSimple(map, prefix + "HostNamePattern", this.HostNamePattern);
            this.SetParamArraySimple(map, prefix + "KubeletArgs.", this.KubeletArgs);
            this.SetParamObj(map, prefix + "Lifecycle.", this.Lifecycle);
            this.SetParamSimple(map, prefix + "RuntimeRootDir", this.RuntimeRootDir);
            this.SetParamSimple(map, prefix + "EnableAutoscaling", this.EnableAutoscaling);
            this.SetParamArraySimple(map, prefix + "InstanceTypes.", this.InstanceTypes);
            this.SetParamSimple(map, prefix + "Replicas", this.Replicas);
            this.SetParamSimple(map, prefix + "ReadyReplicas", this.ReadyReplicas);
            this.SetParamObj(map, prefix + "InternetAccessible.", this.InternetAccessible);
            this.SetParamArrayObj(map, prefix + "DataDisks.", this.DataDisks);
            this.SetParamSimple(map, prefix + "MachineType", this.MachineType);
        }
    }
}

