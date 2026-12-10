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

    public class AlertExtraInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Related attack events
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelateEvent")]
        public RelatedEvent RelateEvent{ get; set; }

        /// <summary>
        /// Leaked content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeakContent")]
        public string LeakContent{ get; set; }

        /// <summary>
        /// Leak APIs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeakAPI")]
        public string LeakAPI{ get; set; }

        /// <summary>
        /// secretID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretID")]
        public string SecretID{ get; set; }

        /// <summary>
        /// Matched rule
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rule")]
        public string Rule{ get; set; }

        /// <summary>
        /// Rule description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleDesc")]
        public string RuleDesc{ get; set; }

        /// <summary>
        /// Protocol port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolPort")]
        public string ProtocolPort{ get; set; }

        /// <summary>
        /// Attack content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackContent")]
        public string AttackContent{ get; set; }

        /// <summary>
        /// Attack IP profiling.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackIPProfile")]
        public string AttackIPProfile{ get; set; }

        /// <summary>
        /// Attack IP tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackIPTags")]
        public string AttackIPTags{ get; set; }

        /// <summary>
        /// Request method
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestMethod")]
        public string RequestMethod{ get; set; }

        /// <summary>
        /// HTTP log
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpLog")]
        public string HttpLog{ get; set; }

        /// <summary>
        /// Attacked domain name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackDomain")]
        public string AttackDomain{ get; set; }

        /// <summary>
        /// File path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilePath")]
        public string FilePath{ get; set; }

        /// <summary>
        /// user_agent
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAgent")]
        public string UserAgent{ get; set; }

        /// <summary>
        /// Request headers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestHeaders")]
        public string RequestHeaders{ get; set; }

        /// <summary>
        /// Login username
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginUserName")]
        public string LoginUserName{ get; set; }

        /// <summary>
        /// Vulnerability name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulnerabilityName")]
        public string VulnerabilityName{ get; set; }

        /// <summary>
        /// Public vulnerability and exposure
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVE")]
        public string CVE{ get; set; }

        /// <summary>
        /// Service process
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceProcess")]
        public string ServiceProcess{ get; set; }

        /// <summary>
        /// File name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// File size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSize")]
        public string FileSize{ get; set; }

        /// <summary>
        /// File MD5
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileMD5")]
        public string FileMD5{ get; set; }

        /// <summary>
        /// Last access time of the file
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileLastAccessTime")]
        public string FileLastAccessTime{ get; set; }

        /// <summary>
        /// File modification time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileModifyTime")]
        public string FileModifyTime{ get; set; }

        /// <summary>
        /// Last access Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecentAccessTime")]
        public string RecentAccessTime{ get; set; }

        /// <summary>
        /// Last modification time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecentModifyTime")]
        public string RecentModifyTime{ get; set; }

        /// <summary>
        /// Virus name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusName")]
        public string VirusName{ get; set; }

        /// <summary>
        /// Virus file tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusFileTags")]
        public string VirusFileTags{ get; set; }

        /// <summary>
        /// Behavioral characteristics
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BehavioralCharacteristics")]
        public string BehavioralCharacteristics{ get; set; }

        /// <summary>
        /// Process name (PID)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessNamePID")]
        public string ProcessNamePID{ get; set; }

        /// <summary>
        /// Process path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessPath")]
        public string ProcessPath{ get; set; }

        /// <summary>
        /// Process command line
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessCommandLine")]
        public string ProcessCommandLine{ get; set; }

        /// <summary>
        /// Process permission
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessPermissions")]
        public string ProcessPermissions{ get; set; }

        /// <summary>
        /// Execute commands
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutedCommand")]
        public string ExecutedCommand{ get; set; }

        /// <summary>
        /// Affected file name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedFileName")]
        public string AffectedFileName{ get; set; }

        /// <summary>
        /// Bait path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DecoyPath")]
        public string DecoyPath{ get; set; }

        /// <summary>
        /// Malicious process file size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaliciousProcessFileSize")]
        public string MaliciousProcessFileSize{ get; set; }

        /// <summary>
        /// MD5 of the malicious process file
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaliciousProcessFileMD5")]
        public string MaliciousProcessFileMD5{ get; set; }

        /// <summary>
        /// Malicious process name (PID)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaliciousProcessNamePID")]
        public string MaliciousProcessNamePID{ get; set; }

        /// <summary>
        /// Malicious process path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaliciousProcessPath")]
        public string MaliciousProcessPath{ get; set; }

        /// <summary>
        /// Malicious process startup time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaliciousProcessStartTime")]
        public string MaliciousProcessStartTime{ get; set; }

        /// <summary>
        /// Command
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandContent")]
        public string CommandContent{ get; set; }

        /// <summary>
        /// Startup user
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartupUser")]
        public string StartupUser{ get; set; }

        /// <summary>
        /// User group
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserGroup")]
        public string UserGroup{ get; set; }

        /// <summary>
        /// Added permission
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewPermissions")]
        public string NewPermissions{ get; set; }

        /// <summary>
        /// Parent process
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentProcess")]
        public string ParentProcess{ get; set; }

        /// <summary>
        /// Class name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassName")]
        public string ClassName{ get; set; }

        /// <summary>
        /// Class loader to which it belongs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassLoader")]
        public string ClassLoader{ get; set; }

        /// <summary>
        /// Individual file size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassFileSize")]
        public string ClassFileSize{ get; set; }

        /// <summary>
        /// Class file MD5
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassFileMD5")]
        public string ClassFileMD5{ get; set; }

        /// <summary>
        /// Parent class name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentClassName")]
        public string ParentClassName{ get; set; }

        /// <summary>
        /// Inherit interfaces
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InheritedInterface")]
        public string InheritedInterface{ get; set; }

        /// <summary>
        /// Annotation
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// Payload content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayloadContent")]
        public string PayloadContent{ get; set; }

        /// <summary>
        /// Callback address profile
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackAddressPortrait")]
        public string CallbackAddressPortrait{ get; set; }

        /// <summary>
        /// Callback address tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackAddressTag")]
        public string CallbackAddressTag{ get; set; }

        /// <summary>
        /// Process MD5
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessMD5")]
        public string ProcessMD5{ get; set; }

        /// <summary>
        /// File permission
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilePermission")]
        public string FilePermission{ get; set; }

        /// <summary>
        /// Information fields that come from log analysis
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FromLogAnalysisData")]
        public KeyValue[] FromLogAnalysisData{ get; set; }

        /// <summary>
        /// Cache hit probe
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitProbe")]
        public string HitProbe{ get; set; }

        /// <summary>
        /// Hit a honeypot
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitHoneyPot")]
        public string HitHoneyPot{ get; set; }

        /// <summary>
        /// Command list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandList")]
        public string CommandList{ get; set; }

        /// <summary>
        /// Description of the attack event
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackEventDesc")]
        public string AttackEventDesc{ get; set; }

        /// <summary>
        /// Process information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessInfo")]
        public string ProcessInfo{ get; set; }

        /// <summary>
        /// Use username and password
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserNameAndPwd")]
        public string UserNameAndPwd{ get; set; }

        /// <summary>
        /// Host protection policy ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyID")]
        public string StrategyID{ get; set; }

        /// <summary>
        /// Host protection policy name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyName")]
        public string StrategyName{ get; set; }

        /// <summary>
        /// Host protection hit policy, which is a combination of the policy ID and policy name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitStrategy")]
        public string HitStrategy{ get; set; }

        /// <summary>
        /// Process name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessName")]
        public string ProcessName{ get; set; }

        /// <summary>
        /// PID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PID")]
        public string PID{ get; set; }

        /// <summary>
        /// Pod name of the container
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodName")]
        public string PodName{ get; set; }

        /// <summary>
        /// Pod ID of the container
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodID")]
        public string PodID{ get; set; }

        /// <summary>
        /// Http response
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Response")]
        public string Response{ get; set; }

        /// <summary>
        /// System call
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemCall")]
        public string SystemCall{ get; set; }

        /// <summary>
        /// Operation type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Verb")]
        public string Verb{ get; set; }

        /// <summary>
        /// Log ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogID")]
        public string LogID{ get; set; }

        /// <summary>
        /// Change content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Different")]
        public string Different{ get; set; }

        /// <summary>
        /// Event type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public string EventType{ get; set; }

        /// <summary>
        /// Event description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Target address (container reverse shell)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetAddress")]
        public string TargetAddress{ get; set; }

        /// <summary>
        /// Malicious request domain name (malicious outbound connection of a container)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaliciousRequestDomain")]
        public string MaliciousRequestDomain{ get; set; }

        /// <summary>
        /// Rule type (exceptional request of the K8s API in the container)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public string RuleType{ get; set; }

        /// <summary>
        /// Requested resource (exceptional request for K8s API of a container)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestURI")]
        public string RequestURI{ get; set; }

        /// <summary>
        /// Request initiating user (container K8s API abnormal request)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestUser")]
        public string RequestUser{ get; set; }

        /// <summary>
        /// Request object (exceptional K8s API request in a container)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestObject")]
        public string RequestObject{ get; set; }

        /// <summary>
        /// object (for exceptional requests from the K8s API in a container)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseObject")]
        public string ResponseObject{ get; set; }

        /// <summary>
        /// File type (container file tampering)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// Tag feature (container malicious outbound connection)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TIType")]
        public string TIType{ get; set; }

        /// <summary>
        /// Source IP address (exceptional request to the K8s API of a container)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIP")]
        public string SourceIP{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "RelateEvent.", this.RelateEvent);
            this.SetParamSimple(map, prefix + "LeakContent", this.LeakContent);
            this.SetParamSimple(map, prefix + "LeakAPI", this.LeakAPI);
            this.SetParamSimple(map, prefix + "SecretID", this.SecretID);
            this.SetParamSimple(map, prefix + "Rule", this.Rule);
            this.SetParamSimple(map, prefix + "RuleDesc", this.RuleDesc);
            this.SetParamSimple(map, prefix + "ProtocolPort", this.ProtocolPort);
            this.SetParamSimple(map, prefix + "AttackContent", this.AttackContent);
            this.SetParamSimple(map, prefix + "AttackIPProfile", this.AttackIPProfile);
            this.SetParamSimple(map, prefix + "AttackIPTags", this.AttackIPTags);
            this.SetParamSimple(map, prefix + "RequestMethod", this.RequestMethod);
            this.SetParamSimple(map, prefix + "HttpLog", this.HttpLog);
            this.SetParamSimple(map, prefix + "AttackDomain", this.AttackDomain);
            this.SetParamSimple(map, prefix + "FilePath", this.FilePath);
            this.SetParamSimple(map, prefix + "UserAgent", this.UserAgent);
            this.SetParamSimple(map, prefix + "RequestHeaders", this.RequestHeaders);
            this.SetParamSimple(map, prefix + "LoginUserName", this.LoginUserName);
            this.SetParamSimple(map, prefix + "VulnerabilityName", this.VulnerabilityName);
            this.SetParamSimple(map, prefix + "CVE", this.CVE);
            this.SetParamSimple(map, prefix + "ServiceProcess", this.ServiceProcess);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FileSize", this.FileSize);
            this.SetParamSimple(map, prefix + "FileMD5", this.FileMD5);
            this.SetParamSimple(map, prefix + "FileLastAccessTime", this.FileLastAccessTime);
            this.SetParamSimple(map, prefix + "FileModifyTime", this.FileModifyTime);
            this.SetParamSimple(map, prefix + "RecentAccessTime", this.RecentAccessTime);
            this.SetParamSimple(map, prefix + "RecentModifyTime", this.RecentModifyTime);
            this.SetParamSimple(map, prefix + "VirusName", this.VirusName);
            this.SetParamSimple(map, prefix + "VirusFileTags", this.VirusFileTags);
            this.SetParamSimple(map, prefix + "BehavioralCharacteristics", this.BehavioralCharacteristics);
            this.SetParamSimple(map, prefix + "ProcessNamePID", this.ProcessNamePID);
            this.SetParamSimple(map, prefix + "ProcessPath", this.ProcessPath);
            this.SetParamSimple(map, prefix + "ProcessCommandLine", this.ProcessCommandLine);
            this.SetParamSimple(map, prefix + "ProcessPermissions", this.ProcessPermissions);
            this.SetParamSimple(map, prefix + "ExecutedCommand", this.ExecutedCommand);
            this.SetParamSimple(map, prefix + "AffectedFileName", this.AffectedFileName);
            this.SetParamSimple(map, prefix + "DecoyPath", this.DecoyPath);
            this.SetParamSimple(map, prefix + "MaliciousProcessFileSize", this.MaliciousProcessFileSize);
            this.SetParamSimple(map, prefix + "MaliciousProcessFileMD5", this.MaliciousProcessFileMD5);
            this.SetParamSimple(map, prefix + "MaliciousProcessNamePID", this.MaliciousProcessNamePID);
            this.SetParamSimple(map, prefix + "MaliciousProcessPath", this.MaliciousProcessPath);
            this.SetParamSimple(map, prefix + "MaliciousProcessStartTime", this.MaliciousProcessStartTime);
            this.SetParamSimple(map, prefix + "CommandContent", this.CommandContent);
            this.SetParamSimple(map, prefix + "StartupUser", this.StartupUser);
            this.SetParamSimple(map, prefix + "UserGroup", this.UserGroup);
            this.SetParamSimple(map, prefix + "NewPermissions", this.NewPermissions);
            this.SetParamSimple(map, prefix + "ParentProcess", this.ParentProcess);
            this.SetParamSimple(map, prefix + "ClassName", this.ClassName);
            this.SetParamSimple(map, prefix + "ClassLoader", this.ClassLoader);
            this.SetParamSimple(map, prefix + "ClassFileSize", this.ClassFileSize);
            this.SetParamSimple(map, prefix + "ClassFileMD5", this.ClassFileMD5);
            this.SetParamSimple(map, prefix + "ParentClassName", this.ParentClassName);
            this.SetParamSimple(map, prefix + "InheritedInterface", this.InheritedInterface);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "PayloadContent", this.PayloadContent);
            this.SetParamSimple(map, prefix + "CallbackAddressPortrait", this.CallbackAddressPortrait);
            this.SetParamSimple(map, prefix + "CallbackAddressTag", this.CallbackAddressTag);
            this.SetParamSimple(map, prefix + "ProcessMD5", this.ProcessMD5);
            this.SetParamSimple(map, prefix + "FilePermission", this.FilePermission);
            this.SetParamArrayObj(map, prefix + "FromLogAnalysisData.", this.FromLogAnalysisData);
            this.SetParamSimple(map, prefix + "HitProbe", this.HitProbe);
            this.SetParamSimple(map, prefix + "HitHoneyPot", this.HitHoneyPot);
            this.SetParamSimple(map, prefix + "CommandList", this.CommandList);
            this.SetParamSimple(map, prefix + "AttackEventDesc", this.AttackEventDesc);
            this.SetParamSimple(map, prefix + "ProcessInfo", this.ProcessInfo);
            this.SetParamSimple(map, prefix + "UserNameAndPwd", this.UserNameAndPwd);
            this.SetParamSimple(map, prefix + "StrategyID", this.StrategyID);
            this.SetParamSimple(map, prefix + "StrategyName", this.StrategyName);
            this.SetParamSimple(map, prefix + "HitStrategy", this.HitStrategy);
            this.SetParamSimple(map, prefix + "ProcessName", this.ProcessName);
            this.SetParamSimple(map, prefix + "PID", this.PID);
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamSimple(map, prefix + "PodID", this.PodID);
            this.SetParamSimple(map, prefix + "Response", this.Response);
            this.SetParamSimple(map, prefix + "SystemCall", this.SystemCall);
            this.SetParamSimple(map, prefix + "Verb", this.Verb);
            this.SetParamSimple(map, prefix + "LogID", this.LogID);
            this.SetParamSimple(map, prefix + "Different", this.Different);
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "TargetAddress", this.TargetAddress);
            this.SetParamSimple(map, prefix + "MaliciousRequestDomain", this.MaliciousRequestDomain);
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "RequestURI", this.RequestURI);
            this.SetParamSimple(map, prefix + "RequestUser", this.RequestUser);
            this.SetParamSimple(map, prefix + "RequestObject", this.RequestObject);
            this.SetParamSimple(map, prefix + "ResponseObject", this.ResponseObject);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "TIType", this.TIType);
            this.SetParamSimple(map, prefix + "SourceIP", this.SourceIP);
        }
    }
}

